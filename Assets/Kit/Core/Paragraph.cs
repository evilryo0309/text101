using System;
using System.Collections.Generic;

namespace Kit
{
    /// <summary>A part of a text that fits on one line.</summary>
    public readonly struct Line
    {
        public readonly int Start, Length;

        public Line(int start, int length)
        {
            Start = start;
            Length = length;
        }
    }

    /// <summary>Breaks text into lines: English between words, Chinese between any two characters.</summary>
    public static class Paragraph
    {
        private const string NeverFirst = "，。、；：？！）」』〉…．,.;:?!)", NeverLast = "（「『〈";

        /// <param name="measure">The width of a text on one line.</param>
        public static List<Line> Wrap(string text, float widest, Func<string, float> measure)
        {
            var lines = new List<Line>();
            int start = 0, end = 0, next = 0;
            for (var i = 1; i <= text.Length; i++)
            {
                if (measure(text.Substring(start, i - start).TrimEnd(' ')) > widest)
                {
                    if (end == start) end = next = i - 1;
                    lines.Add(new Line(start, end - start));
                    start = end = next;
                }
                if (i == text.Length) break;
                if (text[i] == ' ') (end, next) = (i, i + 1);
                else if (CanBreak(text[i - 1], text[i])) end = next = i;
            }
            lines.Add(new Line(start, text.Length - start));
            return lines;
        }

        private static bool CanBreak(char before, char after) =>
            (IsChinese(before) || IsChinese(after)) && NeverLast.IndexOf(before) < 0 && NeverFirst.IndexOf(after) < 0;

        private static bool IsChinese(char letter) => letter >= '\u2E80';
    }
}
