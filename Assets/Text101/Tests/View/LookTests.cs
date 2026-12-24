using System.IO;
using System.Linq;
using Kit;
using Text101;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Stage = Text101.Stage;

/// <summary>Reads both stories and draws the screens into Logs/looks, so a change can be seen without a build.</summary>
public class LookTests
{
    public enum Shape { Tall, Wide, Low }

    [Test]
    public void EveryScreenIsDrawn([Values] Shape shape, [Values] bool chinese)
    {
        // Opening the scene destroys whatever no scene holds, so this comes first.
        var fonts = FontsInTheBuild();
        // The size of the page, and the screen pixels in one of its pixels.
        var (width, height, ratio) = shape == Shape.Tall ? (390, 844, 2) : shape == Shape.Low ? (844, 346, 2) : (1920, 1080, 1);
        var stage = new Stage(Field.Fit(width, height), chinese ? Words.Zh : Words.En, calm: false) { Touch = shape != Shape.Wide };
        var target = new RenderTexture(width * ratio, height * ratio, 0, RenderTextureFormat.ARGB32);
        using var painter = new Painter(Shader.Find("Kit/Paint"));
        var look = new DialLook(painter, fonts);

        void Shoot(string moment, float after, int? down = null)
        {
            for (var left = after; left > 0f; left -= 1f / 60f) stage.Advance(1f / 60f);
            Snap(painter, look, stage, down, target, ratio, $"{shape.ToString().ToLowerInvariant()}-{(chinese ? "zh" : "en")}-{moment}");
        }

        void Press(string keys)
        {
            foreach (var key in keys)
            {
                stage.Advance(1f);
                stage.Hurry();
                stage.Advance(1f);
                Assert.That(stage.Press(key), Is.True, key.ToString());
            }
        }

        try
        {
            Shoot("opening", 0.3f);
            Shoot("title", 1f);
            Press("1");
            Shoot("writing", 1f);
            Shoot("cell", 10f, down: 1);
            Press("MTLOFHPD");
            Shoot("corridor", 10f);
            Press("S");
            Shoot("escaped", 6f);
            Press("02");
            Shoot("clock", 10f);
            Press("131");
            Shoot("bad-ending", 10f);
            Press("02111221");
            Shoot("nest", 10f);
            Press("1");
            Shoot("good-ending", 6f);
        }
        finally
        {
            target.Release();
        }
    }

    [Test]
    public void TheSceneInTheBuildHasItsFontsAndItsShader()
    {
        var property = new SerializedObject(GameInTheBuild()).GetIterator();
        while (property.NextVisible(true))
            if (property.propertyType == SerializedPropertyType.ObjectReference) Assert.That(property.objectReferenceValue, Is.Not.Null, property.name);
    }

    [Test]
    public void EveryPassageFitsAboveItsButtons([Values] bool tall)
    {
        var (width, height) = tall ? (360, 640) : (1024, 768);
        var fonts = FontsInTheBuild();
        var field = Field.Fit(width, height);
        var layout = new Layout(field);
        using var painter = new Painter(Shader.Find("Kit/Paint"));
        painter.Paint(View.Fit(width, height, field.Width, field.Height), () => { });

        foreach (var passage in Prison.Story.Passages.Concat(StoppedClock.Story.Passages))
        {
            var lines = Paragraph.Wrap(passage.Text, layout.TextWidth, part => painter.Measure(fonts.Sans, part, DialLook.TextSize));
            var lastLine = layout.FirstLine + (lines.Count - 1) * DialLook.Leading;
            Assert.That(lastLine + 20f, Is.LessThan(layout.Button(0, Mathf.Max(1, passage.Doors.Count)).Top), passage.Name);
        }
    }

    private static Game GameInTheBuild()
    {
        var scene = EditorSceneManager.OpenScene(EditorBuildSettings.scenes.Single(scene => scene.enabled).path);
        return scene.GetRootGameObjects().Select(root => root.GetComponent<Game>()).Single();
    }

    private static DialFonts FontsInTheBuild()
    {
        var fonts = new SerializedObject(GameInTheBuild()).FindProperty("fonts");
        Font Of(string name) => (Font)fonts.FindPropertyRelative(name).objectReferenceValue;
        return new DialFonts { Wide = Of("Wide"), Serif = Of("Serif"), Sans = Of("Sans") };
    }

    private static void Snap(Painter painter, DialLook look, Stage stage, int? down, RenderTexture target, int ratio, string name)
    {
        var field = stage.Layout.Field;
        RenderTexture.active = target;
        GL.Clear(true, true, Color.black);
        painter.Paint(View.Fit(target.width, target.height, field.Width, field.Height, ratio), () => look.Draw(stage, down));
        var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        RenderTexture.active = null;
        Directory.CreateDirectory("Logs/looks");
        File.WriteAllBytes($"Logs/looks/{name}.png", picture.EncodeToPNG());

        var colors = picture.GetPixels32().Distinct().Take(20).Count();
        Object.DestroyImmediate(picture);
        Assert.That(colors, Is.EqualTo(20), $"{name} is close to empty");
        Assert.That(painter.Shapes.Vertices.Any(v => float.IsNaN(v.X) || float.IsNaN(v.Y)), Is.False, name);
    }
}
