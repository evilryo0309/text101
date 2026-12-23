using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Text101;

public class StoryTests
{
    private static readonly Story[] Stories = { Prison.Story, StoppedClock.Story };

    [TestCaseSource(nameof(Stories))]
    public void EveryPassageCanBeReached(Story story)
    {
        Assert.That(From(story, story.Passages[0]), Is.EquivalentTo(story.Passages));
    }

    [TestCaseSource(nameof(Stories))]
    public void NoPassageIsADeadEndWithoutAnEnding(Story story)
    {
        foreach (var passage in story.Passages) Assert.That(passage.Doors.Count == 0, Is.EqualTo(passage.Ending != Ending.None), passage.Name);
    }

    [TestCaseSource(nameof(Stories))]
    public void AGoodEndingIsAheadWhereverTheReaderCanChoose(Story story)
    {
        foreach (var passage in story.Passages.Where(passage => passage.Doors.Count > 1))
            Assert.That(From(story, passage).Any(ahead => ahead.Won), Is.True, passage.Name);
    }

    [Test]
    public void TheStoppedClockHasGoodAndBadEndings()
    {
        var endings = StoppedClock.Story.Passages.Select(passage => passage.Ending).ToArray();

        Assert.That(endings, Has.Some.EqualTo(Ending.Good).And.Some.EqualTo(Ending.Bad));
    }

    [TestCaseSource(nameof(Stories))]
    public void EveryPassageFitsTheScreen(Story story)
    {
        foreach (var passage in story.Passages)
        {
            Assert.That(passage.Text, Is.Not.Empty.And.EqualTo(passage.Text.Trim()), passage.Name);
            Assert.That(passage.Doors.Count, Is.LessThanOrEqualTo(Layout.MostDoors), passage.Name);
            Assert.That(passage.Doors.Select(door => door.Key), Is.Unique, passage.Name);
        }
    }

    [TestCase("enourage")]
    [TestCase("weilding")]
    [TestCase("staris")]
    [TestCase("Rummagaing")]
    [TestCase("You heart")]
    [TestCase("to to")]
    [TestCase("trouble.You")]
    [TestCase("looking-up")]
    [TestCase("dress-up")]
    public void ThePrisonHasNoTypingMistake(string mistake)
    {
        foreach (var passage in Prison.Story.Passages) Assert.That(passage.Text, Does.Not.Contain(mistake));
    }

    /// <summary>The passage and every one the reader can still get to from it.</summary>
    private static HashSet<Passage> From(Story story, Passage start)
    {
        var reached = new HashSet<Passage>();
        var ahead = new Queue<Passage>(new[] { start });
        while (ahead.Count > 0)
        {
            var passage = ahead.Dequeue();
            if (!reached.Add(passage)) continue;
            foreach (var door in passage.Doors) ahead.Enqueue(story.Find(door.To));
        }
        return reached;
    }
}
