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
        private Vector2Int screen;
        private bool probed, escaped;

        private View View => View.Fit(screen.x, screen.y, stage.Layout.Field.Width, stage.Layout.Field.Height);

        private void Awake()
        {
            screen = new Vector2Int(Screen.width, Screen.height);
            var words = WebPage.Query("lang") == "en" ? Words.En : Words.Zh;
            stage = new Stage(Field.Fit(screen.x, screen.y), words, WebPage.ReducedMotion)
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
            if (stage.Escaped && !escaped) speaker.Play(Chimes.Won);
            escaped = stage.Escaped;
            if (probed) WebPage.ShareState(stage.Describe(View));
        }

        private void OnPostRender() => painter.Paint(View, () => look.Draw(stage, taps.Down));

        private void FollowScreen()
        {
            var now = new Vector2Int(Screen.width, Screen.height);
            if (now == screen) return;
            screen = now;
            stage.Resize(Field.Fit(now.x, now.y));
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
