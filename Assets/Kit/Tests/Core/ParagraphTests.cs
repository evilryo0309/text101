using System.Linq;
using Kit;
using NUnit.Framework;

public class ParagraphTests
{
    /// <summary>Chinese characters are two wide and all others one.</summary>
    private static string[] Lines(string text, float widest) =>
        Paragraph.Wrap(text, widest, part => part.Sum(letter => letter > '\u2E80' ? 2 : 1))
            .Select(line => text.Substring(line.Start, line.Length)).ToArray();

    [Test]
    public void AShortTextIsOneLine() => Assert.That(Lines("the door", 20f), Is.EqualTo(new[] { "the door" }));

    [Test]
    public void EnglishBreaksBetweenWordsAndDropsTheSpace() =>
        Assert.That(Lines("the door is locked", 9f), Is.EqualTo(new[] { "the door", "is locked" }));

    [Test]
    public void AWordThatIsTooLongIsCut() =>
        Assert.That(Lines("a fingerprint", 6f), Is.EqualTo(new[] { "a", "finger", "print" }));

    [Test]
    public void ChineseBreaksAnywhereButKeepsACommaAndABracketWithTheirWord()
    {
        Assert.That(Lines("半夜漲潮開船", 8f), Is.EqualTo(new[] { "半夜漲潮", "開船" }));
        Assert.That(Lines("半夜漲潮，開船", 8f), Is.EqualTo(new[] { "半夜漲", "潮，開船" }));
        Assert.That(Lines("兩個字〈越獄〉", 8f), Is.EqualTo(new[] { "兩個字", "〈越獄〉" }));
    }

    [Test]
    public void AnEmptyTextIsOneEmptyLine() => Assert.That(Lines("", 8f), Is.EqualTo(new[] { "" }));
}
