using System;
using System.Collections.Generic;
using System.Linq;
using Kit;
using Text101;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Stage = Text101.Stage;

/// <summary>Opens every passage on phones held both ways and reads every word on the screen.</summary>
public class ReadableTests
{
    private const float SmallText = 16f, AnyText = 12f;
    // A box has a pixel of room around its letter, and wide letters in one word lean over each other.
    private const float Above = 3f, Beside = 6f;

    /// <summary>Phones, also with the bars of the browser and of the page around the game.</summary>
    private static readonly Vector2Int[] Phones =
    {
        new Vector2Int(360, 596), new Vector2Int(360, 740), new Vector2Int(390, 844), new Vector2Int(430, 932),
        new Vector2Int(667, 331), new Vector2Int(844, 296), new Vector2Int(844, 346), new Vector2Int(844, 390), new Vector2Int(932, 430),
    };

    [Test]
    public void EveryWordCanBeReadOnAPhone([ValueSource(nameof(Phones))] Vector2Int phone, [Values] bool chinese, [Values] bool touch)
    {
        var fonts = FontsInTheBuild();
        var field = Field.Fit(phone.x, phone.y);
        var view = View.Fit(phone.x, phone.y, field.Width, field.Height);
        using var painter = new Painter(Shader.Find("Kit/Paint"));
        var look = new DialLook(painter, fonts);
        var reader = new LetterReader(painter, fonts.Sans, fonts.Serif, fonts.Wide);
        var target = new RenderTexture(16, 16, 0, RenderTextureFormat.ARGB32);
        RenderTexture.active = target;

        Stage Open() => new Stage(field, chinese ? Words.Zh : Words.En, calm: false) { Touch = touch };

        void Read(string screen, Stage stage)
        {
            stage.Hurry();
            stage.Advance(3f);
            painter.Paint(view, () => look.Draw(stage, null));
            Check(screen, reader.Read(), stage, view, fonts);
        }

        try
        {
            Read("title", Open());
            var stories = new[] { Prison.Story, StoppedClock.Story };
            for (var story = 0; story < stories.Length; story++)
                foreach (var passage in stories[story].Passages)
                {
                    var stage = Open();
                    stage.Advance(1f);
                    foreach (var door in WayTo(passage, stories[story]).Prepend(story))
                    {
                        Assert.That(stage.Choose(door), Is.True);
                        stage.Hurry();
                        stage.Advance(1f);
                    }
                    Assert.That(stage.Passage, Is.SameAs(passage));
                    Read(passage.Name, stage);
                }
        }
        finally
        {
            RenderTexture.active = null;
            target.Release();
        }
    }

    /// <summary>The doors from the start of a story to a passage.</summary>
    private static IEnumerable<int> WayTo(Passage passage, Story story)
    {
        var ways = new Dictionary<Passage, int[]> { [story.Passages[0]] = Array.Empty<int>() };
        var open = new Queue<Passage>(ways.Keys);
        while (!ways.ContainsKey(passage))
        {
            var from = open.Dequeue();
            for (var door = 0; door < from.Doors.Count; door++)
            {
                var to = story.Find(from.Doors[door].To);
                if (ways.TryAdd(to, ways[from].Append(door).ToArray())) open.Enqueue(to);
            }
        }
        return ways[passage];
    }

    [Test]
    public void TheSoundButtonIsLargeEnoughForAFinger([ValueSource(nameof(Phones))] Vector2Int phone)
    {
        var field = Field.Fit(phone.x, phone.y);
        var view = View.Fit(phone.x, phone.y, field.Width, field.Height);
        float left = phone.x, right = 0f, top = phone.y, bottom = 0f;
        for (var x = phone.x - 100; x <= phone.x; x++)
            for (var y = 0; y <= 100; y++)
            {
                if (!DialPen.MuteHolds(view, view.Left + x / view.Scale, view.Top + y / view.Scale)) continue;
                (left, right) = (Mathf.Min(left, x), Mathf.Max(right, x));
                (top, bottom) = (Mathf.Min(top, y), Mathf.Max(bottom, y));
            }

        Assert.That((right - left, bottom - top), Is.GreaterThanOrEqualTo((44f, 44f)));
    }

    private static void Check(string screen, IReadOnlyList<Letter> letters, Stage stage, View view, DialFonts fonts)
    {
        Assert.That(letters.Count, Is.GreaterThan(6), $"{screen} has no words");
        var pixels = view.Scale;
        Assert.That(letters.Min(letter => letter.Size) * pixels, Is.GreaterThanOrEqualTo(AnyText - 0.01f), $"{screen}: the smallest word");
        var small = letters.Where(letter => letter.Font == fonts.Sans).ToArray();
        if (small.Length > 0) Assert.That(small.Min(letter => letter.Size) * pixels, Is.GreaterThanOrEqualTo(SmallText - 0.01f), $"{screen}: the smallest small text");

        var layout = stage.Layout;
        var sound = new Rect(view.Right - 44f / pixels, view.Top, 44f / pixels, 44f / pixels);
        for (var i = 0; i < letters.Count; i++)
        {
            var box = letters[i].Box;
            Assert.That(box.xMin >= view.Left && box.xMax <= view.Right && box.yMin >= view.Top && box.yMax <= view.Bottom, Is.True, $"{screen}: cut at {box}");
            Assert.That(box.Overlaps(sound), Is.False, $"{screen}: on the sound button at {box}");
            Assert.That(OnTheRim(box, layout), Is.False, $"{screen}: on the rim of the dial at {box}");
            foreach (var button in stage.Buttons)
                Assert.That(IsOutside(box, button.Zone) || IsInside(box, button.Zone), Is.True, $"{screen}: across the edge of a button at {box}");
            for (var k = i + 1; k < letters.Count; k++) Assert.That(IsOver(box, letters[k].Box, pixels), Is.False, $"{screen}: over another word at {box}");
        }
    }

    private static bool OnTheRim(Rect box, in Layout layout)
    {
        var dial = new Vector2(layout.DialX, layout.DialY);
        var near = new Vector2(Mathf.Clamp(dial.x, box.xMin, box.xMax), Mathf.Clamp(dial.y, box.yMin, box.yMax));
        var far = new Vector2(Mathf.Max(dial.x - box.xMin, box.xMax - dial.x), Mathf.Max(dial.y - box.yMin, box.yMax - dial.y));
        return Vector2.Distance(near, dial) < layout.DialRadius + 22f && far.magnitude > layout.DialRadius * 0.72f;
    }

    private static bool IsOver(Rect one, Rect other, float pixels) =>
        Mathf.Min(one.xMax, other.xMax) - Mathf.Max(one.xMin, other.xMin) > Beside / pixels && Mathf.Min(one.yMax, other.yMax) - Mathf.Max(one.yMin, other.yMin) > Above / pixels;

    private static bool IsOutside(Rect box, in Zone zone) => box.xMax <= zone.Left || box.xMin >= zone.Right || box.yMax <= zone.Top || box.yMin >= zone.Bottom;

    private static bool IsInside(Rect box, in Zone zone) => box.xMin >= zone.Left && box.xMax <= zone.Right && box.yMin >= zone.Top && box.yMax <= zone.Bottom;

    private static DialFonts FontsInTheBuild()
    {
        var scene = EditorSceneManager.OpenScene(EditorBuildSettings.scenes.Single(scene => scene.enabled).path);
        var game = scene.GetRootGameObjects().Select(root => root.GetComponent<Game>()).Single(found => found != null);
        var fonts = new SerializedObject(game).FindProperty("fonts");
        Font Of(string name) => (Font)fonts.FindPropertyRelative(name).objectReferenceValue;
        return new DialFonts { Wide = Of("Wide"), Serif = Of("Serif"), Sans = Of("Sans") };
    }
}
