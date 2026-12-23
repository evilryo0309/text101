using System.Collections.Generic;
using System.Linq;
using Kit;
using NUnit.Framework;
using Text101;

public class StageTests
{
    private static Stage New(bool calm = false) => new Stage(Field.Fit(390f, 844f), Words.En, calm);

    /// <summary>Opens a story and presses the keys of its doors, each after the text is complete.</summary>
    private static Stage Read(string keys)
    {
        var stage = New();
        foreach (var key in keys)
        {
            Wait(stage, 30f);
            Assert.That(stage.Press(key), Is.True, $"{key} on {stage.Passage?.Name ?? "the title"}");
        }
        return stage;
    }

    private static void Wait(Stage stage, float seconds)
    {
        for (var left = seconds; left > 0f; left -= 0.1f) stage.Advance(0.1f);
    }

    private static string TextOf(Stage stage) => stage.Passage.Text.Substring(0, stage.Shown);

    private static IEnumerable<string> LabelsOf(Stage stage) => stage.Buttons.Select(button => button.Label);

    [Test]
    public void ThePrisonCanBeEscapedWithTheKeysOfTheFirstVersion()
    {
        var stage = Read("1MTLOFHPDS");
        Wait(stage, 30f);

        Assert.That((stage.Passage.Name, stage.Ended, stage.Caption), Is.EqualTo(("courtyard", true, "You got out")));
        Assert.That(LabelsOf(stage), Is.EqualTo(new[] { "BACK TO START" }));
    }

    [TestCase("2", "頭好痛..")]
    [TestCase("20", "眼前好糊，剛剛好像聽到一個小聲音掉下來...")]
    [TestCase("21", "咳咳咳...怎麼有東西掉到我的喉嚨")]
    public void TheWholePassageIsWritten(string keys, string text)
    {
        var stage = Read(keys);
        Wait(stage, 30f);

        Assert.That(TextOf(stage), Is.EqualTo(text));
    }

    [TestCase("20")]
    [TestCase("21")]
    public void WhereTheStoryStopsTheKeysLeadBackToTheTitle(string keys)
    {
        var stage = Read(keys);
        Wait(stage, 30f);

        Assert.That(stage.Press('1'), Is.False);
        Assert.That(stage.Press('0'), Is.True);
        Assert.That(stage.OnTitle, Is.True);
    }

    [Test]
    public void ThePassageIsWrittenLetterByLetterAndThenTheButtonsCome()
    {
        var stage = Read("1");
        stage.Advance(0.5f);
        Assert.That(TextOf(stage), Is.EqualTo("You are in a prison cell, and "));
        Assert.That(stage.Buttons, Is.Empty);

        Wait(stage, 30f);
        Assert.That(LabelsOf(stage), Is.EqualTo(new[] { "VIEW THE SHEETS", "VIEW THE MIRROR", "VIEW THE LOCK" }));
    }

    [TestCase('M')]
    [TestCase(Stage.Enter)]
    public void AKeyDuringTheWritingFinishesTheTextAndChoosesNothing(char key)
    {
        var stage = Read("1");
        stage.Advance(0.1f);

        Assert.That(stage.Press(key), Is.False);
        Assert.That((stage.Passage.Name, stage.Writing), Is.EqualTo(("cell", false)));
        Assert.That(stage.Press(key), Is.False, "the buttons are not there yet");
    }

    [Test]
    public void APassageThatWasReadBeforeIsThereAtOnce()
    {
        var stage = Read("1MR");

        Assert.That((stage.Passage.Name, stage.Writing), Is.EqualTo(("cell", false)));
    }

    [Test]
    public void ACalmReaderDoesNotWaitForTheLetters()
    {
        var stage = New(calm: true);
        Wait(stage, 1f);
        stage.Press('1');

        Assert.That(stage.Writing, Is.False);
    }

    [Test]
    public void EnterChoosesTheAmberButtonOnly()
    {
        var stage = New();
        Wait(stage, 1f);
        Assert.That(stage.Press(Stage.Enter), Is.True);
        Wait(stage, 30f);

        Assert.That(stage.Press(Stage.Enter), Is.False, "three doors, none of them amber");
    }

    [Test]
    public void AKeyOfNoDoorDoesNothing()
    {
        var stage = Read("1");
        Wait(stage, 30f);

        Assert.That(stage.Press('X'), Is.False);
        Assert.That(stage.Passage.Name, Is.EqualTo("cell"));
    }

    [Test]
    public void TheDialCountsTheScenesAndForgetsThemOnTheTitle()
    {
        var stage = Read("1MR");
        Assert.That((stage.Digits.Now, stage.Caption), Is.EqualTo((2, "of 18 scenes")));

        stage = Read("1MTLOFHPDS0");
        Assert.That(stage.Digits.Now, Is.EqualTo(2017));
        Wait(stage, 1f);
        stage.Press('2');
        Assert.That(stage.Digits.Now, Is.EqualTo(1));
    }
}
