using System;
using System.Collections.Generic;
using System.IO;

public class TreeNode
{
    public string Name { get; set; } = "";
    public List<TreeNode> Children { get; set; } = new List<TreeNode>();
}

public class TreeBuilder
{
    private const string BeginPrefix = "BEGIN ";
    private const string EndMarker = "END";

    public static TreeNode Build(string[]? lines)
    {
        if (lines == null)
        {
            throw new ArgumentNullException(nameof(lines), "Массив строк не может быть null.");
        }

        int lineIndex = 0;

        // Пропускаем возможные пустые строки в начале файла
        while (lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex >= lines.Length)
        {
            throw new FormatException("Файл не содержит корневого каталога.");
        }

        string rootName = lines[lineIndex].Trim();
        if (rootName == EndMarker || rootName.StartsWith(BeginPrefix))
        {
            throw new FormatException($"Некорректное имя корневого каталога: \"{rootName}\".");
        }

        TreeNode root = new TreeNode { Name = rootName };
        lineIndex++;

        ParseChildren(lines, ref lineIndex, root, depth: 0);

        return root;
    }

    private static void ParseChildren(string[] lines, ref int lineIndex, TreeNode parent, int depth)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();

            if (line == "")
            {
                lineIndex++;
                continue;
            }

            if (line == EndMarker)
            {
                if (depth == 0)
                {
                    throw new FormatException($"Обнаружен лишний маркер END на строке {lineIndex + 1}.");
                }

                lineIndex++;
                return;
            }

            if (line.StartsWith(BeginPrefix))
            {
                string folderName = line.Substring(BeginPrefix.Length).Trim();
                if (folderName == "")
                {
                    throw new FormatException($"Не указано имя каталога после BEGIN на строке {lineIndex + 1}.");
                }

                TreeNode child = new TreeNode { Name = folderName };
                parent.Children.Add(child);

                // Переходим на следующую строку перед входом в рекурсию
                lineIndex++;
                ParseChildren(lines, ref lineIndex, child, depth + 1);
                continue;
            }

            throw new FormatException($"Неизвестная инструкция на строке {lineIndex + 1}: \"{line}\".");
        }

        if (depth > 0)
        {
            throw new FormatException($"Не найден закрывающий маркер END для каталога \"{parent.Name}\".");
        }
    }

    public static string Format(TreeNode? root)
    {
        if (root == null)
        {
            throw new ArgumentNullException(nameof(root), "Корневой узел дерева не может быть null.");
        }

        List<string> outputLines = new List<string>();
        outputLines.Add(root.Name);

        FormatChildren(root.Children, "", outputLines);

        return string.Join(Environment.NewLine, outputLines);
    }

    private static void FormatChildren(List<TreeNode> children, string indent, List<string> outputLines)
    {
        for (int i = 0; i < children.Count; i++)
        {
            TreeNode child = children[i];
            bool isLast = i == children.Count - 1;

            string branch = isLast ? "└─" : "├─";
            outputLines.Add(indent + branch + child.Name);

            string childIndent = indent + (isLast ? "  " : "│ ");
            FormatChildren(child.Children, childIndent, outputLines);
        }
    }
}

public class Program
{
    public static void Main()
    {
        const string filePath = "tree.txt";

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Ошибка: файл \"{filePath}\" не найден.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filePath);
            TreeNode root = TreeBuilder.Build(lines);
            string formattedTree = TreeBuilder.Format(root);

            Console.WriteLine(formattedTree);
        }
        catch (FormatException ex)
        {
            Console.WriteLine($"Ошибка формата файла: {ex.Message}");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Ошибка чтения файла: {ex.Message}");
        }
    }
}