using System;
using System.IO;
using NUnit.Framework;
public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        var character = new Character("Mage", 100);
        character.TakeDamage(150);
        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void Heal_DoesNotExceedMaxHealth()
    {
        var character = new Character("Aria", 100);
        character.TakeDamage(30);
        character.Heal(50);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Constructor_ThrowsOnInvalidNameOrMaxHealth()
    {
        Assert.Throws<ArgumentException>(() => new Character("", 100));
        Assert.Throws<ArgumentException>(() => new Character("   ", 100));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Character("Aria", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Character("Aria", -20));
    }

    [Test]
    public void NegativeArguments_ThrowArgumentOutOfRangeException()
    {
        var character = new Character("Aria", 100);

        Assert.Throws<ArgumentOutOfRangeException>(() => character.TakeDamage(-10));
        Assert.Throws<ArgumentOutOfRangeException>(() => character.Heal(-5));
        Assert.Throws<ArgumentOutOfRangeException>(() => character.GainExperience(-25));
        Assert.Throws<ArgumentOutOfRangeException>(() => character.AddGold(-15));
        Assert.Throws<ArgumentOutOfRangeException>(() => character.SpendGold(-1));
    }

    [Test]
    public void SpendGold_ThrowsAndPreservesBalance_WhenNotEnoughGold()
    {
        var character = new Character("Aria", 100);
        character.AddGold(50);

        Assert.Throws<InvalidOperationException>(() => character.SpendGold(75));
        Assert.That(character.Gold, Is.EqualTo(50));
    }

    [Test]
    public void LevelUp_ThrowsWhenExperienceIsInsufficient()
    {
        var character = new Character("Aria", 100);
        character.GainExperience(50);

        Assert.Throws<InvalidOperationException>(() => character.LevelUp());
        Assert.That(character.Level, Is.EqualTo(1));
    }

    [Test]
    public void LevelUp_IncreasesLevelStatsAndRestoresHealth()
    {
        var character = new Character("Aria", 100);
        character.TakeDamage(40);
        character.GainExperience(120);

        character.LevelUp();

        Assert.That(character.Level, Is.EqualTo(2));
        Assert.That(character.Experience, Is.EqualTo(20));
        Assert.That(character.Strength, Is.EqualTo(12));
        Assert.That(character.Defense, Is.EqualTo(6));
        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void Load_ReadsCharacterFromFile()
    {
        string tempPath = Path.Combine(Path.GetTempPath(), "character-test-" + Guid.NewGuid() + ".txt");

        try
        {
            File.WriteAllText(tempPath, "Aria|Mage|100|1|0|50|12|5");
            Character loaded = Character.Load(tempPath);

            Assert.That(loaded.Name, Is.EqualTo("Aria"));
            Assert.That(loaded.CharacterClass, Is.EqualTo("Mage"));
            Assert.That(loaded.MaxHealth, Is.EqualTo(100));
            Assert.That(loaded.Health, Is.EqualTo(100));
            Assert.That(loaded.Level, Is.EqualTo(1));
            Assert.That(loaded.Experience, Is.EqualTo(0));
            Assert.That(loaded.Gold, Is.EqualTo(50));
            Assert.That(loaded.Strength, Is.EqualTo(12));
            Assert.That(loaded.Defense, Is.EqualTo(5));
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }
}