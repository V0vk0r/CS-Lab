using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Newtonsoft.Json;

public class SaveEntry
{
    [JsonProperty("name")]
    public string Name { get; set; } = "";

    [JsonProperty("file")]
    public string FileName { get; set; } = "";

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}

public class Position
{
    [JsonProperty("x")]
    public int X { get; set; }

    [JsonProperty("y")]
    public int Y { get; set; }
}

public class SaveData
{
    [JsonProperty("character")]
    public string Character { get; set; } = "";

    [JsonProperty("map")]
    public string Map { get; set; } = "";

    [JsonProperty("position")]
    public Position Position { get; set; } = new Position();

    [JsonProperty("health")]
    public int Health { get; set; }

    [JsonProperty("inventory")]
    public List<string> Inventory { get; set; } = new List<string>();
}

public class Program
{
    public static void Main()
    {
        string indexPath = "index.json";
        string savesDirectory = "saves";
        string backupsDirectory = "backups";

        Directory.CreateDirectory(savesDirectory);
        Directory.CreateDirectory(backupsDirectory);

        List<SaveEntry>? entries = LoadIndex(indexPath);
        if (entries == null)
        {
            return;
        }

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n----- Менеджер сохранений -----");
            Console.WriteLine("1. Показать список сохранений");
            Console.WriteLine("2. Посмотреть данные сохранения");
            Console.WriteLine("3. Изменить данные персонажа");
            Console.WriteLine("4. Создать резервную копию");
            Console.WriteLine("5. Восстановить резервную копию");
            Console.WriteLine("6. Удалить сохранение");
            Console.WriteLine("7. Выйти");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                PrintIndex(entries);
            }
            else if (choice == "2")
            {
                SaveEntry? entry = AskForEntry(entries);
                if (entry != null)
                {
                    SaveData? save = LoadSave(savesDirectory, entry);
                    if (save != null)
                    {
                        PrintSave(entry, save);
                    }
                }
            }
            else if (choice == "3")
            {
                SaveEntry? entry = AskForEntry(entries);
                if (entry != null)
                {
                    SaveData? save = LoadSave(savesDirectory, entry);
                    if (save != null)
                    {
                        EditSave(save);
                        SaveGame(savesDirectory, entry, save);

                        DateTime now = DateTime.Now;
                        entry.UpdatedAt = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, now.Second);
                        SaveIndex(indexPath, entries);

                        Console.WriteLine("Изменения сохранены.");
                    }
                }
            }
            else if (choice == "4")
            {
                SaveEntry? entry = AskForEntry(entries);
                if (entry != null)
                {
                    CreateBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "5")
            {
                SaveEntry? entry = AskForEntry(entries);
                if (entry != null)
                {
                    RestoreBackup(savesDirectory, backupsDirectory, entry);
                }
            }
            else if (choice == "6")
            {
                SaveEntry? entry = AskForEntry(entries);
                if (entry != null)
                {
                    DeleteSave(savesDirectory, indexPath, entries, entry);
                }
            }
            else if (choice == "7")
            {
                isRunning = false;
                Console.WriteLine("Выход из программы.");
            }
            else
            {
                Console.WriteLine("Неизвестная команда. Введите число от 1 до 7.");
            }
        }
    }

    public static List<SaveEntry>? LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine($"Ошибка: файл индекса не найден ({indexPath}).");
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath);
            List<SaveEntry>? entries = JsonConvert.DeserializeObject<List<SaveEntry>>(json);

            if (entries == null)
            {
                Console.WriteLine("Ошибка: файл индекса пуст или имеет неверный формат.");
                return null;
            }

            return entries;
        }
        catch (Exception)
        {
            Console.WriteLine($"Ошибка: не удалось прочитать JSON из файла индекса ({indexPath}).");
            return null;
        }
    }

    public static SaveData? LoadSave(string savesDirectory, SaveEntry? entry)
    {
        if (entry == null)
        {
            Console.WriteLine("Ошибка: запись сохранения не указана.");
            return null;
        }

        string savePath = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(savePath))
        {
            Console.WriteLine($"Ошибка: файл сохранения не найден ({savePath}).");
            return null;
        }

        try
        {
            string json = File.ReadAllText(savePath);
            SaveData? save = JsonConvert.DeserializeObject<SaveData>(json);

            if (save == null)
            {
                Console.WriteLine($"Ошибка: файл сохранения пуст ({entry.FileName}).");
                return null;
            }

            if (save.Position == null)
            {
                save.Position = new Position();
            }

            if (save.Inventory == null)
            {
                save.Inventory = new List<string>();
            }

            return save;
        }
        catch (Exception)
        {
            Console.WriteLine($"Ошибка: файл сохранения содержит некорректный JSON ({entry.FileName}).");
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine("\n--- Данные сохранения ---");
        Console.WriteLine($"Сохранение: {entry.Name}");
        Console.WriteLine($"Персонаж: {save.Character}");
        Console.WriteLine($"Карта: {save.Map}");
        Console.WriteLine($"Координаты: X = {save.Position.X}, Y = {save.Position.Y}");
        Console.WriteLine($"Здоровье: {save.Health}");

        if (save.Inventory == null || save.Inventory.Count == 0)
        {
            Console.WriteLine("Инвентарь: пусто");
        }
        else
        {
            string itemsText = string.Join(", ", save.Inventory);
            Console.WriteLine($"Инвентарь: {itemsText}");
        }
    }

    public static SaveEntry? FindByName(List<SaveEntry>? entries, string? name)
    {
        if (entries == null || name == null)
        {
            return null;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            SaveEntry? current = entries[i];
            if (current != null && string.Equals(current.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                return current;
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        Directory.CreateDirectory(savesDirectory);
        string savePath = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText(savePath, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        string json = JsonConvert.SerializeObject(entries, Newtonsoft.Json.Formatting.Indented);
        File.WriteAllText(indexPath, json);
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string sourcePath = Path.Combine(savesDirectory, entry.FileName);
        if (!File.Exists(sourcePath))
        {
            Console.WriteLine($"Ошибка: файл сохранения не найден ({sourcePath}).");
            return;
        }

        Directory.CreateDirectory(backupsDirectory);
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        File.Copy(sourcePath, backupPath, overwrite: true);
        Console.WriteLine($"Резервная копия создана: {backupPath}");
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string backupPath = Path.Combine(backupsDirectory, entry.FileName);
        if (!File.Exists(backupPath))
        {
            Console.WriteLine($"Ошибка: резервная копия для \"{entry.Name}\" не найдена.");
            return;
        }

        Directory.CreateDirectory(savesDirectory);
        string targetPath = Path.Combine(savesDirectory, entry.FileName);
        File.Copy(backupPath, targetPath, overwrite: true);
        Console.WriteLine($"Сохранение \"{entry.Name}\" восстановлено из резервной копии.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string savePath = Path.Combine(savesDirectory, entry.FileName);

        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Console.WriteLine($"Файл {entry.FileName} удалён.");
        }
        else
        {
            Console.WriteLine($"Предупреждение: файл {entry.FileName} уже отсутствует на диске.");
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);
        Console.WriteLine($"Запись \"{entry.Name}\" удалена из индекса.");
    }

    private static void PrintIndex(List<SaveEntry> entries)
    {
        if (entries.Count == 0)
        {
            Console.WriteLine("Список сохранений пуст.");
            return;
        }

        Console.WriteLine("\n--- Список сохранений ---");
        for (int i = 0; i < entries.Count; i++)
        {
            SaveEntry entry = entries[i];
            string updatedText = entry.UpdatedAt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture);
            Console.WriteLine($"{i + 1}. {entry.Name} (файл: {entry.FileName}, обновлено: {updatedText})");
        }
    }

    private static SaveEntry? AskForEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        string? name = Console.ReadLine();

        SaveEntry? entry = FindByName(entries, name);
        if (entry == null)
        {
            Console.WriteLine("Сохранение с таким именем не найдено.");
        }

        return entry;
    }

    private static void EditSave(SaveData save)
    {
        Console.WriteLine("Оставьте строку пустой и нажмите Enter, чтобы не менять значение.");

        Console.Write($"Новая карта (текущая: {save.Map}): ");
        string? newMap = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newMap))
        {
            save.Map = newMap;
        }

        Console.Write($"Новая координата X (текущая: {save.Position.X}): ");
        string? xInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(xInput))
        {
            int newX;
            bool xOk = int.TryParse(xInput, out newX);
            if (xOk)
            {
                save.Position.X = newX;
            }
            else
            {
                Console.WriteLine("Некорректное число, координата X не изменена.");
            }
        }

        Console.Write($"Новая координата Y (текущая: {save.Position.Y}): ");
        string? yInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(yInput))
        {
            int newY;
            bool yOk = int.TryParse(yInput, out newY);
            if (yOk)
            {
                save.Position.Y = newY;
            }
            else
            {
                Console.WriteLine("Некорректное число, координата Y не изменена.");
            }
        }

        Console.Write($"Новое здоровье (текущее: {save.Health}): ");
        string? healthInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(healthInput))
        {
            int newHealth;
            bool healthOk = int.TryParse(healthInput, out newHealth);
            if (healthOk)
            {
                save.Health = newHealth;
            }
            else
            {
                Console.WriteLine("Некорректное число, здоровье не изменено.");
            }
        }

        string currentInventory = string.Join(", ", save.Inventory);
        Console.Write($"Новый инвентарь через запятую (текущий: {currentInventory}): ");
        string? inventoryInput = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(inventoryInput))
        {
            string[] parts = inventoryInput.Split(',');
            List<string> newInventory = new List<string>();

            for (int i = 0; i < parts.Length; i++)
            {
                string item = parts[i].Trim();
                if (item != "")
                {
                    newInventory.Add(item);
                }
            }

            save.Inventory = newInventory;
        }
    }
}