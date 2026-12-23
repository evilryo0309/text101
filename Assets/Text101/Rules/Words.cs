namespace Text101
{
    /// <summary>Every text on screen outside the stories. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public const string Name = "TEXT101";

        public string Subtitle, Pick, Prison, Clock;
        public string Scenes, Escaped, GoodEnding, BadEnding, Back;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public string Of(Ending ending) => ending switch
        {
            Ending.Escape => Escaped,
            Ending.Good => GoodEnding,
            _ => BadEnding,
        };

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Subtitle = "2017 年的練習作，2026 年重做",
            Pick = "兩個文字冒險。〈越獄〉是英文，〈停住的鐘〉是中文，結局有好有壞。",
            Prison = "越獄",
            Clock = "停住的鐘",
            Scenes = "共 {0} 個場景",
            Escaped = "你逃出來了",
            GoodEnding = "好結局",
            BadEnding = "壞結局",
            Back = "回到開頭",
        };

        public static readonly Words En = new Words
        {
            Subtitle = "A 2017 exercise, remade in 2026",
            Pick = "Two text adventures. The prison is in English. The stopped clock is in Chinese, with good endings and bad ones.",
            Prison = "THE PRISON",
            Clock = "THE STOPPED CLOCK",
            Scenes = "of {0} scenes",
            Escaped = "You got out",
            GoodEnding = "A good ending",
            BadEnding = "A bad ending",
            Back = "BACK TO START",
        };
    }
}
