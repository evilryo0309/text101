using System.Collections.Generic;
using Kit;
using UnityEngine;

namespace Text101
{
    /// <summary>
    /// Draws the game as the round date dial of the portfolio site, with the story next to it. The rim has one part for
    /// each scene. Amber are the ones the reader has seen, and the hand is this one.
    /// </summary>
    public sealed class DialLook
    {
        public const float TextSize = 18f, Leading = 29f;

        /// <summary>The band of scenes, as shares of the radius.</summary>
        private const float Inner = 0.72f, Middle = (1f + Inner) / 2f;
        /// <summary>Space between two scenes, in units along the rim.</summary>
        private const float Between = 4f;
        /// <summary>Room for the key at the left end of a button, and the narrowest button that has it.</summary>
        private const float KeyRoom = 44f, NarrowestWithKey = 240f;

        private readonly Painter painter;
        private readonly DialFonts fonts;
        private (string Text, float Size, float Width, float Scale) wrapped;
        private List<Line> lines;

        public DialLook(Painter painter, DialFonts fonts)
        {
            this.painter = painter;
            this.fonts = fonts;
        }

        public void Draw(Stage stage, int? down)
        {
            var pen = new DialPen(painter, fonts, stage.ChineseDoors, stage.Calm);
            var layout = stage.Layout;
            pen.Sky(layout.DialX, layout.DialY, layout.DialRadius, stage.Clock);
            if (stage.Won) Dial.Burst(pen.Shapes, layout.DialX, layout.DialY, stage.Age, layout.DialRadius / 44f, DialInk.Now);
            DrawDial(pen, stage);
            if (stage.OnTitle) DrawTitle(pen, stage);
            else DrawPassage(pen, stage);
            DrawButtons(pen, stage, down);
            if (stage.Won && !stage.Calm) Dial.Shards(pen.Shapes, layout.DialX, layout.DialY, stage.Age, Stage.FirstYear, 34f, layout.DialRadius / 74f, DialInk.Then);
            if (stage.OnTitle) pen.Iris(layout.DialX, layout.DialY, stage.Age);
            pen.Mute(stage.Muted);
        }

        private static float Angle(float share) => Dial.Up + share * Dial.Turn;

        private static void DrawDial(in DialPen pen, Stage stage)
        {
            var (shapes, layout) = (pen.Shapes, stage.Layout);
            float x = layout.DialX, y = layout.DialY, radius = layout.DialRadius, band = radius * (1f - Inner);
            shapes.Disc(x, y, radius, DialInk.Disc);
            if (stage.OnTitle) shapes.Ring(x, y, radius * Middle, band, DialInk.Now);
            else
            {
                var scenes = stage.Story.Passages;
                var gap = Between / (radius * Dial.Turn);
                for (var i = 0; i < scenes.Count; i++)
                    shapes.Arc(x, y, radius * Middle, Angle((float)i / scenes.Count + gap), Angle((i + 1f) / scenes.Count - gap), band,
                        stage.Seen(scenes[i]) ? DialInk.Now : DialInk.ThenDark);
            }

            shapes.Ring(x, y, radius + 9f, 1.5f, DialInk.Tick);
            for (var i = 0; i < 40; i++)
                Dial.TickMark(shapes, x, y, Angle(i / 40f), radius + 9f, radius + (i % 10 == 0 ? 22f : 14f), 1.5f, DialInk.Tick);
            if (!stage.OnTitle) Dial.TickMark(shapes, x, y, Angle(stage.Hand), radius * Inner - 6f, radius + 22f, 4f, DialInk.Light);
            pen.Digits(stage.Digits, x, y, radius * 0.42f, radius * 1.16f, DialInk.Light);
        }

        private void DrawTitle(in DialPen pen, Stage stage)
        {
            var (words, layout) = (stage.Words, stage.Layout);
            var x = layout.TextMiddle;
            pen.Name(Words.Name, x, layout.Name, layout.NameSize);
            pen.Body(words.Subtitle, x, layout.Name + 30f, 15f, layout.TextWidth, DialInk.Then);
            if (layout.Field.Low)
            {
                pen.Body(words.Pick, x, layout.Name + 64f, 16f, layout.TextWidth, DialInk.Light);
                return;
            }
            var size = painter.View.AtLeast(16f, DialPen.Readable);
            pen.Paragraph(words.Pick, Lines(pen, words.Pick, size, layout.TextWidth), int.MaxValue, x, layout.Name + 78f, size, size * 1.6875f, DialInk.Light, pivot: 0.5f);
        }

        private void DrawPassage(in DialPen pen, Stage stage)
        {
            var (layout, text) = (stage.Layout, stage.Passage.Text);
            var ended = stage.Ended && !stage.Writing;
            pen.Body(stage.Caption, layout.DialX, layout.Caption, 16f, layout.DialRadius * 3f, ended ? DialInk.Now : DialInk.Then);
            var size = painter.View.AtLeast(TextSize, DialPen.Readable);
            pen.Paragraph(text, Lines(pen, text, size, layout.TextWidth), stage.Shown, layout.TextLeft, layout.FirstLine, size, Leading * size / TextSize, DialInk.Light);
        }

        /// <summary>Wrapping measures every word, so it is done once for each text and size of the window.</summary>
        private List<Line> Lines(in DialPen pen, string text, float size, float width)
        {
            var now = (text, size, width, painter.View.Scale);
            if (now == wrapped) return lines;
            wrapped = now;
            return lines = pen.Wrap(text, size, width);
        }

        private static void DrawButtons(in DialPen pen, Stage stage, int? down)
        {
            var share = stage.ButtonShare;
            foreach (var button in stage.Buttons)
            {
                var showsKey = !stage.Touch && button.Zone.Width >= NarrowestWithKey;
                pen.Button(button, button.Choice == down, share, showsKey ? KeyRoom : 0f);
                if (!showsKey) continue;
                var ink = button.Main ? DialInk.OnNow : DialInk.Then;
                pen.Body(stage.Doors[button.Choice].Key.ToString(), button.Zone.Left + 28f, button.Zone.Y + 5.5f, 15f, 24f, ink.Fade(share));
            }
        }
    }
}
