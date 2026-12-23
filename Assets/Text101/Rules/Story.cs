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

    /// <summary>How a story stops at a passage. An escape is the good ending of the prison.</summary>
    public enum Ending { None, Escape, Good, Bad }

    /// <summary>One screen of a story. It has doors, or it is an ending.</summary>
    public sealed class Passage
    {
        public readonly string Name, Text;
        public readonly Ending Ending;
        public readonly IReadOnlyList<Door> Doors;

        public bool Won => Ending == Ending.Escape || Ending == Ending.Good;

        public Passage(string name, string text, params Door[] doors)
        {
            Name = name;
            Text = text;
            Doors = doors;
        }

        public Passage(string name, Ending ending, string text) : this(name, text) => Ending = ending;
    }

    public sealed class Story
    {
        public readonly bool Chinese;
        private readonly Passage[] passages;

        /// <summary>Every passage. The story opens with the first one.</summary>
        public IReadOnlyList<Passage> Passages => passages;

        public Story(bool chinese, params Passage[] passages)
        {
            Chinese = chinese;
            this.passages = passages;
        }

        public Passage Find(string name) => passages.Single(passage => passage.Name == name);

        public int PlaceOf(Passage passage) => Array.IndexOf(passages, passage);
    }
}
