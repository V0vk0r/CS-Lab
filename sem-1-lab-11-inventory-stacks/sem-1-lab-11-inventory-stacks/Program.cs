using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class ItemStack
{
    public string Name { get; }
    public int Count { get; }
    public ItemStack(string name, int count)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Название предмета не может быть пустым.", nameof(name));
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Количество предметов в стопке должно быть больше нуля.");
        }

        Name = name.Trim();
        Count = count;
    }

    public ItemStack[] Split(int parts)
    {
        if (parts <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(parts), "Количество частей должно быть больше нуля.");
        }

        if (parts > Count)
        {
            throw new InvalidOperationException($"Нельзя разделить стопку из {Count} предметов на {parts} частей.");
        }

        int baseCount = Count / parts;
        int remainder = Count % parts;

        ItemStack[] result = new ItemStack[parts];
        result[0] = new ItemStack(Name, baseCount + remainder);

        for (int i = 1; i < parts; i++)
        {
            result[i] = new ItemStack(Name, baseCount);
        }

        return result;
    }

    public static ItemStack operator +(ItemStack left, ItemStack right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (!string.Equals(left.Name, right.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Нельзя объединить разные предметы: \"{left.Name}\" и \"{right.Name}\".");
        }

        return new ItemStack(left.Name, left.Count + right.Count);
    }

    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (stack is null)
        {
            throw new ArgumentNullException(nameof(stack));
        }

        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Вычитаемое количество должно быть больше нуля.");
        }

        if (amount >= stack.Count)
        {
            throw new InvalidOperationException("Нельзя забрать все или больше предметов, чем есть в стопке.");
        }

        return new ItemStack(stack.Name, stack.Count - amount);
    }

    public static ItemStack operator -(ItemStack left, ItemStack right)
    {
        if (left is null)
        {
            throw new ArgumentNullException(nameof(left));
        }

        if (right is null)
        {
            throw new ArgumentNullException(nameof(right));
        }

        if (!string.Equals(left.Name, right.Name, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException($"Нельзя вычесть разные предметы: \"{left.Name}\" и \"{right.Name}\".");
        }

        if (right.Count >= left.Count)
        {
            throw new InvalidOperationException("Нельзя вычесть стопку большего или равного размера.");
        }

        return new ItemStack(left.Name, left.Count - right.Count);
    }

    public static bool operator ==(ItemStack? left, ItemStack? right)
    {
        if (ReferenceEquals(left, right))
        {
            return true;
        }

        if (left is null || right is null)
        {
            return false;
        }

        return string.Equals(left.Name, right.Name, StringComparison.OrdinalIgnoreCase)
            && left.Count == right.Count;
    }

    public static bool operator !=(ItemStack? left, ItemStack? right)
    {
        return !(left == right);
    }

    public override bool Equals(object? obj)
    {
        if (obj is ItemStack other)
        {
            return this == other;
        }

        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Name.ToLowerInvariant(), Count);
    }

    public override string ToString()
    {
        return $"{Name} x{Count}";
    }
}

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        List<ItemStack> stacks = LoadStacks("stacks.txt");
        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n----- Инвентарь -----");
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки (+)");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Уменьшить стопку (-)");
            Console.WriteLine("5 - Сравнить стопки (== / !=)");
            Console.WriteLine("6 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string? choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    CreateStackMenu(stacks);
                }
                else if (choice == "2")
                {
                    MergeStacksMenu(stacks);
                }
                else if (choice == "3")
                {
                    SplitStackMenu(stacks);
                }
                else if (choice == "4")
                {
                    SubtractStackMenu(stacks);
                }
                else if (choice == "5")
                {
                    CompareStacksMenu(stacks);
                }
                else if (choice == "6")
                {
                    PrintAllStacks(stacks);
                }
                else if (choice == "0")
                {
                    isRunning = false;
                    Console.WriteLine("Выход из программы.");
                }
                else
                {
                    Console.WriteLine("Неизвестная команда.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка ввода: {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Невозможная операция: {ex.Message}");
            }
        }
    }

    public static List<ItemStack> LoadStacks(string filePath)
    {
        List<ItemStack> stacks = new List<ItemStack>();

        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Файл \"{filePath}\" не найден. Инвентарь пуст.");
            return stacks;
        }

        string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split('|');
            if (parts.Length != 2)
            {
                continue;
            }

            string name = parts[0].Trim();
            int count;
            bool countOk = int.TryParse(parts[1], out count);

            if (countOk && !string.IsNullOrWhiteSpace(name) && count > 0)
            {
                stacks.Add(new ItemStack(name, count));
            }
        }

        return stacks;
    }

    private static void CreateStackMenu(List<ItemStack> stacks)
    {
        Console.Write("Введите название предмета: ");
        string? name = Console.ReadLine();
        int count = ReadInt("Введите количество: ");

        ItemStack created = new ItemStack(name ?? "", count);
        stacks.Add(created);
        Console.WriteLine($"Создана стопка: {created}");
    }

    private static void MergeStacksMenu(List<ItemStack> stacks)
    {
        if (stacks.Count < 2)
        {
            Console.WriteLine("Для объединения нужно минимум две стопки.");
            return;
        }

        PrintAllStacks(stacks);
        int firstIndex = ReadStackIndex(stacks, "Номер первой стопки: ");
        int secondIndex = ReadStackIndex(stacks, "Номер второй стопки: ");

        if (firstIndex == secondIndex)
        {
            Console.WriteLine("Нельзя объединить стопку саму с собой.");
            return;
        }

        ItemStack merged = stacks[firstIndex] + stacks[secondIndex];

        if (firstIndex > secondIndex)
        {
            stacks.RemoveAt(firstIndex);
            stacks[secondIndex] = merged;
        }
        else
        {
            stacks.RemoveAt(secondIndex);
            stacks[firstIndex] = merged;
        }

        Console.WriteLine($"Результат объединения: {merged}");
    }

    private static void SplitStackMenu(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        PrintAllStacks(stacks);
        int index = ReadStackIndex(stacks, "Номер стопки для разделения: ");
        int partsCount = ReadInt("На сколько частей разделить: ");

        ItemStack[] splitParts = stacks[index].Split(partsCount);

        stacks.RemoveAt(index);
        for (int i = 0; i < splitParts.Length; i++)
        {
            stacks.Insert(index + i, splitParts[i]);
        }

        Console.WriteLine("Стопка разделена на:");
        for (int i = 0; i < splitParts.Length; i++)
        {
            Console.WriteLine($"- {splitParts[i]}");
        }
    }

    private static void SubtractStackMenu(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        PrintAllStacks(stacks);
        int index = ReadStackIndex(stacks, "Номер стопки: ");
        int amount = ReadInt("Сколько предметов забрать: ");

        ItemStack updated = stacks[index] - amount;
        stacks[index] = updated;
        Console.WriteLine($"Обновлённая стопка: {updated}");
    }

    private static void CompareStacksMenu(List<ItemStack> stacks)
    {
        if (stacks.Count < 2)
        {
            Console.WriteLine("Для сравнения нужно минимум две стопки.");
            return;
        }

        PrintAllStacks(stacks);
        int firstIndex = ReadStackIndex(stacks, "Номер первой стопки: ");
        int secondIndex = ReadStackIndex(stacks, "Номер второй стопки: ");

        ItemStack first = stacks[firstIndex];
        ItemStack second = stacks[secondIndex];

        if (first == second)
        {
            Console.WriteLine($"Стопки одинаковые: {first} == {second}");
        }
        else if (first != second)
        {
            Console.WriteLine($"Стопки различаются: {first} != {second}");
        }
    }

    private static void PrintAllStacks(List<ItemStack> stacks)
    {
        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        Console.WriteLine("\nТекущие стопки:");
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
    }

    private static int ReadStackIndex(List<ItemStack> stacks, string prompt)
    {
        while (true)
        {
            int number = ReadInt(prompt);
            if (number >= 1 && number <= stacks.Count)
            {
                return number - 1;
            }

            Console.WriteLine($"Введите число от 1 до {stacks.Count}.");
        }
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            int value;

            if (int.TryParse(input, out value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }
}