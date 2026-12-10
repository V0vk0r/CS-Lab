using NUnit.Framework;
using System;
using System.IO;
using System.Reflection.Emit;

[TestFixture]
public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        var tree = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
    }

    [Test]
    public void BuildAndFormat_HandlesBlankLinesAndBranchesCorrectly()
    {
        string[] lines =
        {
            "A",
            "",
            "BEGIN B",
            "BEGIN C",
            "END",
            "",
            "BEGIN D",
            "END",
            "END",
            "",
            "BEGIN E",
            "END"
        };

        TreeNode root = TreeBuilder.Build(lines);
        string actual = TreeBuilder.Format(root);

        string expected = string.Join(Environment.NewLine, new[]
        {
            "A",
            "├─B",
            "│ ├─C",
            "│ └─D",
            "└─E"
        });

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Format_UsesSpacesInsteadOfVerticalLineUnderLastNode()
    {
        string[] lines =
        {
            "Root",
            "BEGIN LastFolder",
            "BEGIN NestedFile",
            "END",
            "END"
        };

        TreeNode root = TreeBuilder.Build(lines);
        string actual = TreeBuilder.Format(root);

        string expected = string.Join(Environment.NewLine, new[]
        {
            "Root",
            "└─LastFolder",
            "  └─NestedFile"
        });

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test]
    public void Build_ThrowsFormatException_WhenEndMarkerIsMissing()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END"
        };

        Assert.Throws<FormatException>(() => TreeBuilder.Build(lines));
    }

    [Test]
    public void Build_ThrowsFormatException_WhenUnexpectedEndMarkerOccurs()
    {
        string[] lines =
        {
            "A",
            "END"
        };

        Assert.Throws<FormatException>(() => TreeBuilder.Build(lines));
    }
}