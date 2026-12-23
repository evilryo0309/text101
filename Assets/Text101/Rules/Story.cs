using System;
using System.Collections.Generic;
using System.Linq;

namespace Text101
{
    /// <summary>One thing the reader can do next.</summary>
    public readonly struct Door
    {
        /// <summary>The key that chooses it on a computer.</summary>
        public readonly char Key;
        public readonly string Label;
        /// <summary>The name of the passage it leads to.</summary>
        public readonly string To;

        public Door(char key, string label, string to = null)
        {
            Key = key;
            Label = label;
            To = to;
        }
    }

    /// <summary>One screen of a story. It is an ending when it has no doors.</summary>
    public sealed class Passage
    {
        public readonly string Name, Text;
        public readonly IReadOnlyList<Door> Doors;

        public Passage(string name, string text, params Door[] doors)
        {
            Name = name;
            Text = text;
            Doors = doors;
        }
    }

    public sealed class Story
    {
        public readonly bool Chinese;
        /// <summary>False when the author stopped before the end.</summary>
        public readonly bool Finished;
        private readonly Passage[] passages;

        /// <summary>Every passage. The story opens with the first one.</summary>
        public IReadOnlyList<Passage> Passages => passages;

        public Story(bool chinese, bool finished, params Passage[] passages)
        {
            Chinese = chinese;
            Finished = finished;
            this.passages = passages;
        }

        public Passage Find(string name) => passages.Single(passage => passage.Name == name);

        public int PlaceOf(Passage passage) => Array.IndexOf(passages, passage);
    }
}
