using System;
using System.Collections.Generic;
using System.Linq;
using Kit;

namespace Text101
{
    /// <summary>The title and the story the reader is in, with all a look needs to draw it.</summary>
    public sealed class Stage
    {
        /// <summary>The year of the first version. The dial shows it on the title.</summary>
        public const int FirstYear = 2017;

        /// <summary>How long a new screen ignores the reader, so a second tap on the last one does not choose here.</summary>
        public const float Rest = 0.4f;

        public const char Enter = '\n';

        private const float ChineseASecond = 14f, EnglishASecond = 60f;

        private static readonly Story[] Stories = { Prison.Story, Headache.Story };

        private readonly Glide hand = new Glide(0.7f);
        private readonly HashSet<Passage> seen = new HashSet<Passage>();
        private float written;

        public readonly Words Words;
        /// <summary>True when the reader asked the system for reduced motion.</summary>
        public readonly bool Calm;

        public readonly Odometer Digits = new Odometer(FirstYear);

        /// <summary>The open story, or null on the title.</summary>
        public Story Story { get; private set; }
        public Passage Passage { get; private set; }

        /// <summary>Seconds since the text of this screen was complete.</summary>
        public float Age { get; private set; }
        /// <summary>Seconds since the page opened.</summary>
        public float Clock { get; private set; }

        public Layout Layout { get; private set; }
        /// <summary>True for a reader who uses a finger, false for one with keys or a mouse.</summary>
        public bool Touch { get; set; }
        public bool Muted { get; set; }

        /// <summary>Where this passage is on the ring.</summary>
        public float Hand => hand.Now;

        public bool OnTitle => Story == null;
        /// <summary>True on a passage that leads nowhere.</summary>
        public bool Ended => !OnTitle && Passage.Doors.Count == 0;

        /// <summary>How many characters of the passage are on the screen.</summary>
        public int Shown => OnTitle ? 0 : Math.Min((int)written, Passage.Text.Length - 1);
        public bool Writing => !OnTitle && Shown < Passage.Text.Length - 1;

        /// <summary>How far the buttons of this screen have come in. They work from 1.</summary>
        public float ButtonShare => Writing ? 0f : Curve.Seg(Age, 0f, Rest);

        /// <summary>True when the buttons are written in Chinese.</summary>
        public bool ChineseDoors => OnTitle || Ended ? Words.Chinese : Story.Chinese;

        /// <summary>True once the reader has read the last passage of a story that has an end.</summary>
        public bool Escaped => Ended && !Writing && Story.Finished;

        /// <summary>The line under the dial.</summary>
        public string Caption
        {
            get
            {
                if (Escaped) return Words.TheEnd;
                return Ended && !Writing ? Words.Unfinished : string.Format(Words.Scenes, Story.Passages.Count);
            }
        }

        /// <summary>What the reader can do here, in the order of the buttons.</summary>
        public IReadOnlyList<Door> Doors
        {
            get
            {
                if (OnTitle) return new[] { new Door('1', Words.Prison), new Door('2', Words.Headache) };
                return Ended && Story.Finished ? new[] { new Door('0', Words.Back) } : Passage.Doors;
            }
        }

        /// <summary>The choice is the number of the door.</summary>
        public IReadOnlyList<Button<int>> Buttons
        {
            get
            {
                if (Writing) return Array.Empty<Button<int>>();
                var doors = Doors;
                return doors.Select((door, i) => new Button<int>(i, door.Label, Layout.Button(i, doors.Count), IsMain(i))).ToArray();
            }
        }

        public Stage(in Field field, Words words, bool calm)
        {
            Layout = new Layout(field);
            Words = words;
            Calm = calm;
        }

        public void Resize(in Field field) => Layout = new Layout(field);

        public bool Seen(Passage passage) => seen.Contains(passage);

        /// <summary>True for the amber button, which Enter also chooses.</summary>
        private bool IsMain(int door) => OnTitle ? door == 0 : Doors.Count == 1;

        public void Advance(float dt)
        {
            Clock += dt;
            hand.Tick(dt);
            Digits.Tick(dt);
            if (Writing) written += dt * (Story.Chinese ? ChineseASecond : EnglishASecond);
            else Age += dt;
        }

        /// <summary>Writes the rest of the passage at once.</summary>
        public void Hurry()
        {
            if (!OnTitle) written = Passage.Text.Length;
        }

        /// <summary>Takes the key of a door, or Enter for the amber button. While the text is being written, they only finish it.</summary>
        /// <returns>True when the key chose a door.</returns>
        public bool Press(char key)
        {
            var doors = Doors;
            if (doors.Count == 0 && !Writing) return Choose(key - '0');
            for (var i = 0; i < doors.Count && !Writing; i++)
                if (key == doors[i].Key || key == Enter && IsMain(i)) return Choose(i);
            if (key == Enter || doors.Any(door => door.Key == key)) Hurry();
            return false;
        }

        /// <returns>False when the choice comes too soon.</returns>
        public bool Choose(int door)
        {
            if (ButtonShare < 1f) return false;
            if (OnTitle) Open(Stories[door]);
            else if (Ended && Story.Finished) Open(null);
            else Show(Story.Find(Doors[door].To));
            return true;
        }

        /// <summary>The game as JSON, for tools/play.mjs.</summary>
        public string Describe(in View view) =>
            $"{{\"step\":\"{(OnTitle ? "Title" : "Reading")}\",\"scene\":{Probe.Quote(OnTitle ? "" : Passage.Name)}," +
            $"\"text\":{Probe.Quote(OnTitle ? "" : Passage.Text.Substring(0, Shown))},\"caption\":{Probe.Quote(OnTitle ? "" : Caption)}," +
            $"\"seen\":{seen.Count},\"ready\":{(ButtonShare < 1f ? "false" : "true")},\"buttons\":{Probe.Buttons(Buttons, view)}}}";

        private void Open(Story story)
        {
            Story = story;
            seen.Clear();
            if (story != null) Show(story.Passages[0]);
            else
            {
                Passage = null;
                Age = 0f;
                Digits.Show(FirstYear);
            }
        }

        private void Show(Passage passage)
        {
            Passage = passage;
            Age = 0f;
            written = 0f;
            if (!seen.Add(passage) || Calm) Hurry();
            hand.To((Story.PlaceOf(passage) + 0.5f) / Story.Passages.Count);
            Digits.Show(seen.Count);
        }
    }
}
