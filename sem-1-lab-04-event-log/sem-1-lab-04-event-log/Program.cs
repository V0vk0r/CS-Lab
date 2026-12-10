using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class LogEntry
{
    public DateTime Timestamp;
    public string Level = "";
    public string Category = "";
    public string Message = "";
}

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] entries = ParseLog(lines);

        string status = GetServerStatus(entries);
        int warningCount = CountByLevel(entries, "Warning");
        int errorCount = CountByLevel(entries, "Error");
        int fatalCount = CountByLevel(entries, "Fatal");

        Console.WriteLine($"Всего записей: {entries.Length}");
        Console.WriteLine($"Статус сервера: {status}");
        Console.WriteLine($"Warning: {warningCount}");
        Console.WriteLine($"Error: {errorCount}");
        Console.WriteLine($"Fatal: {fatalCount}");
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        List<LogEntry> entries = new List<LogEntry>();

        if (lines == null)
        {
            return entries.ToArray();
        }

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            LogEntry entry = ParseLine(line);
            entries.Add(entry);
        }

        return entries.ToArray();
    }

    private static LogEntry ParseLine(string line)
    {
        LogEntry entry = new LogEntry();

        string timestampText = line.Substring(0, 23);
        entry.Timestamp = DateTime.Parse(timestampText, CultureInfo.InvariantCulture);

        int firstOpenBracket = line.IndexOf('[');
        int firstCloseBracket = line.IndexOf(']', firstOpenBracket);
        int secondOpenBracket = line.IndexOf('[', firstCloseBracket);
        int secondCloseBracket = line.IndexOf(']', secondOpenBracket);

        entry.Level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
        entry.Category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);
        entry.Message = line.Substring(secondCloseBracket + 2);

        return entry;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();

        if (entries == null)
        {
            return result.ToArray();
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null)
            {
                continue;
            }

            if (entry.Timestamp.Date == date.Date)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();

        if (entries == null)
        {
            return result.ToArray();
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null)
            {
                continue;
            }

            if (entry.Level == level)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();

        if (entries == null)
        {
            return result.ToArray();
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null)
            {
                continue;
            }

            if (entry.Category == category)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();

        if (entries == null || text == null)
        {
            return result.ToArray();
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null || entry.Message == null)
            {
                continue;
            }

            if (entry.Message.Contains(text, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        if (entries == null)
        {
            return count;
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null)
            {
                continue;
            }

            if (entry.Level == level)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasError = false;

        if (entries == null)
        {
            return "Сервер работает штатно";
        }

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (entry == null)
            {
                continue;
            }

            if (entry.Level == "Fatal" && entry.Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entry.Level == "Error" || entry.Level == "Fatal")
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }
}