using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using NUnit.Framework;

[TestFixture]
public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        var result = new ItemStack("Камень", 10).Split(3);
        Assert.That(result.Select(x => x.Count), Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Constructor_ThrowsOnInvalidNameOrCount()
    {
        Assert.Throws<ArgumentException>(() => new ItemStack("", 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack("Камень", 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => new ItemStack("Камень", -5));
    }

    [Test]
    public void AdditionOperator_MergesSameItemsCaseInsensitively()
    {
        var first = new ItemStack("Камень", 25);
        var second = new ItemStack("камень", 40);

        ItemStack merged = first + second;

        Assert.That(merged.Name, Is.EqualTo("Камень"));
        Assert.That(merged.Count, Is.EqualTo(65));
    }

    [Test]
    public void AdditionOperator_ThrowsWhenItemNamesDiffer()
    {
        var stone = new ItemStack("Камень", 25);
        var torch = new ItemStack("Факел", 40);

        Assert.Throws<InvalidOperationException>(() =>
        {
            var _ = stone + torch;
        });
    }

    [Test]
    public void SubtractionOperators_DecreaseStackCount()
    {
        var stack = new ItemStack("Факел", 40);
        var part = new ItemStack("Факел", 15);

        ItemStack afterAmount = stack - 10;
        ItemStack afterStack = stack - part;

        Assert.That(afterAmount.Count, Is.EqualTo(30));
        Assert.That(afterStack.Count, Is.EqualTo(25));
    }

    [Test]
    public void SubtractionOperators_ThrowOnInvalidOperands()
    {
        var stone = new ItemStack("Камень", 20);
        var torch = new ItemStack("Факел", 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => { var _ = stone - 0; });
        Assert.Throws<InvalidOperationException>(() => { var _ = stone - 20; });
        Assert.Throws<InvalidOperationException>(() => { var _ = stone - 25; });
        Assert.Throws<InvalidOperationException>(() => { var _ = stone - torch; });
    }

    [Test]
    public void EqualityOperators_CompareByContentAndHandleNull()
    {
        var a = new ItemStack("Камень", 50);
        var b = new ItemStack("камень", 50);
        var c = new ItemStack("Камень", 30);
        ItemStack? missing = null;

        Assert.That(a == b, Is.True);
        Assert.That(a != b, Is.False);
        Assert.That(a == c, Is.False);
        Assert.That(a != c, Is