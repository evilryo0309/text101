namespace Text101
{
    /// <summary>The story Ian Ho began in Chinese and did not finish.</summary>
    public static class Headache
    {
        public static readonly Story Story = new Story(chinese: true, finished: false,
            new Passage("A0", "頭好痛..",
                new Door('0', "坐起來", "B0"),
                new Door('1', "繼續躺著", "B1")),
            new Passage("B0", "眼前好糊，剛剛好像聽到一個小聲音掉下來..."),
            new Passage("B1", "咳咳咳...怎麼有東西掉到我的喉嚨"));
    }
}
