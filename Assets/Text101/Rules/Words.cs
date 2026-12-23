namespace Text101
{
    /// <summary>Every text on screen outside the stories. After a change here, run tools/fonts.py so the fonts hold the new characters.</summary>
    public sealed class Words
    {
        public const string Name = "TEXT101";

        public string Subtitle, Pick, Prison, Headache;
        public string Scenes, TheEnd, Unfinished, Back;

        /// <summary>True when the words are Chinese and need the Chinese title font.</summary>
        public bool Chinese;

        public static readonly Words Zh = new Words
        {
            Chinese = true,
            Subtitle = "2017 年的練習作，2026 年重做",
            Pick = "兩個文字冒險。〈越獄〉是英文，逃得出去。〈頭好痛〉是中文，只寫了開頭。",
            Prison = "越獄",
            Headache = "頭好痛",
            Scenes = "共 {0} 個場景",
            TheEnd = "你逃出來了",
            Unfinished = "故事只寫到這裡",
            Back = "回到開頭",
        };

        public static readonly Words En = new Words
        {
            Subtitle = "A 2017 exercise, remade in 2026",
            Pick = "Two text adventures. The prison is in English, and you can get out. The headache is in Chinese, and only its start was written.",
            Prison = "THE PRISON",
            Headache = "THE HEADACHE",
            Scenes = "of {0} scenes",
            TheEnd = "You got out",
            Unfinished = "The story was never finished",
            Back = "BACK TO START",
        };
    }
}
