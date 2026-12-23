using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using Text101;

public class StoryTests
{
    private static readonly Story[] Stories = { Prison.Story, Headache.Story };

    [TestCaseSource(nameof(Stories))]
    public void EveryPassageCanBeReached(Story story)
    {
        var reached = new HashSet<Passage>();
        var ahead = new Queue<Passage>(new[] { story.Passages[0] });
        while (ahead.Count > 0)
        {
            var passage = ahead.Dequeue();
            if (!reached.Add(passage)) continue;
            foreach (var door in passage.Doors) ahead.Enqueue(story.Find(door.To));
        }
        Assert.That(reached, Is.EquivalentTo(story.Passages));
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
}
