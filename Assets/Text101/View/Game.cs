using Kit;
using UnityEngine;

namespace Text101
{
    /// <summary>Connects the page, the fingers and the speaker to the rules, and the rules to the look.</summary>
    [RequireComponent(typeof(Camera), typeof(AudioListener))]
    public sealed class Game : MonoBehaviour
    {
        private const string MutedKey = "muted";

        [SerializeField] private DialFonts fonts;
        [SerializeField] private Shader paint;

        private readonly Taps<int> taps = new Taps<int>();
        private Stage stage;
        private Painter painter;
        private DialLook look;
        private Speaker speaker;
        /// <summary>Width and height in screen pixels, and how many of them are one pixel of the page.</summary>
        private Vector3 screen;
        private bool probed, won;

        private static Vector3 ScreenNow => new Vector3(Screen.width, Screen.height, WebPage.PixelRatio);
        private Field FieldNow => Field.Fit(screen.x / screen.z, screen.y / screen.z);
        private View View => View.Fit(screen.x, screen.y, stage.Layout.Field.Width, stage.Layout.Field.Height, screen.z);

        private void Awake()
        {
            screen = ScreenNow;
            var words = WebPage.Query("lang") == "en" ? Words.En : Words.Zh;
            stage = new Stage(FieldNow, words, WebPage.ReducedMotion)
            {
                Touch = WebPage.FingerFirst,
                Muted = PlayerPrefs.GetInt(MutedKey) == 1,
            };
            painter = new Painter(paint);
            look = new DialLook(painter, fonts);
            speaker = new Speaker(gameObject) { Muted = stage.Muted };
            foreach (var sound in new[] { Chimes.Tap, Chimes.Won }) speaker.Prepare(sound);
            probed = WebPage.Query("probe") != null;
            WebPage.SleepWhenHidden();
        }

        private void OnDestroy() => painter.Dispose();

        private void Update()
        {
            FollowScreen();
            stage.Advance(Time.unscaledDeltaTime);
            if (ReadKeys() || ReadPointer()) speaker.Play(Chimes.Tap);
            if (stage.Won && !won) speaker.Play(Chimes.Won);
            won = stage.Won;
            if (probed) WebPage.ShareState(stage.Describe(View));
        }

        private void OnPostRender() => painter.Paint(View, () => look.Draw(stage, taps.Down));

        private void FollowScreen()
        {
            var now = ScreenNow;
            if (now == screen) return;
            screen = now;
            stage.Resize(FieldNow);
        }

        /// <returns>True when a key chose something.</returns>
        private bool ReadKeys()
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space)) return stage.Press(Stage.Enter);
            foreach (var door in stage.Doors)
                if (Input.GetKeyDown((KeyCode)char.ToLowerInvariant(door.Key))) return stage.Press(door.Key);
            return false;
        }

        /// <returns>True when a finger chose something.</returns>
        private bool ReadPointer()
        {
            var pointer = Pointer.Read();
            View.ToField(pointer.At.x, pointer.At.y, out var x, out var y);
            var choice = taps.Follow(pointer.Began, pointer.Held, x, y, stage.Buttons);
            if (pointer.Began)
            {
                stage.Touch = pointer.Touch;
                if (DialPen.MuteHolds(View, x, y)) ToggleSound();
                else if (stage.Writing) stage.Hurry();
            }
            return choice != null && stage.Choose(choice.Value);
        }

        private void ToggleSound()
        {
            stage.Muted = speaker.Muted = !speaker.Muted;
            PlayerPrefs.SetInt(MutedKey, stage.Muted ? 1 : 0);
            PlayerPrefs.Save();
        }
    }
}
