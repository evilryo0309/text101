using System;
using Kit;

namespace Text101
{
    /// <summary>Where everything stands. The dial is above the text on a phone and next to it on a desktop.</summary>
    public readonly struct Layout
    {
        /// <summary>The most doors a passage can have.</summary>
        public const int MostDoors = 3;

        private const float ButtonHeight = 64f, Gap = 10f;

        public readonly Field Field;
        public readonly float DialX, DialY, DialRadius;
        /// <summary>The column of text and buttons.</summary>
        public readonly float TextLeft, TextWidth;
        /// <summary>Baselines: the line under the dial, the first line of the story, and the name on the title.</summary>
        public readonly float Caption, FirstLine, Name;
        private readonly float bottom;

        public float TextMiddle => TextLeft + TextWidth / 2f;

        public Layout(in Field field)
        {
            Field = field;
            if (field.Tall)
            {
                TextWidth = Math.Min(field.Width - 48f, 480f);
                TextLeft = (field.Width - TextWidth) / 2f;
                DialX = field.Width / 2f;
                DialY = 140f;
                DialRadius = 84f;
                FirstLine = 322f;
                Name = 338f;
                bottom = field.Height - 44f;
            }
            else
            {
                const float dial = 290f, between = 56f;
                TextWidth = Math.Min(460f, field.Width - dial - between - 40f);
                var left = (field.Width - dial - between - TextWidth) / 2f;
                TextLeft = left + dial + between;
                DialX = left + dial / 2f;
                DialY = 246f;
                DialRadius = 118f;
                FirstLine = 92f;
                Name = 128f;
                bottom = field.Height - 34f;
            }
            Caption = DialY + DialRadius + 54f;
        }

        /// <summary>The place of a button in a stack that ends at the bottom.</summary>
        public Zone Button(int index, int count) =>
            new Zone(TextMiddle, bottom - ButtonHeight / 2f - (count - 1 - index) * (ButtonHeight + Gap), TextWidth, ButtonHeight);
    }
}
