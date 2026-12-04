using System;
using System.IO;
using System.Globalization;

public class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        string report = BuildReport(lines);
        Console.WriteLine(report);
    }

    public static string BuildReport(string[] lines)
    {
        bool isEventRunning = false;

        DateTime eventDate = DateTime.MinValue;
        string winner = "";
        int winnerPoints = 0;
        string eventItem = "";
        string consolationReward = "";
        int warningCount = 0;
        int errorCount = 0;

        string startMarker = "Событие началось: Восстание Ледяного Пламени";
        string endMarker = "Событие \"Восстание Ледяного Пламени\" закрыто";

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line == null)
            {
                continue;
            }

            if (line.Contains(startMarker))
            {
                isEventRunning = true;
                eventDate = ParseEventDate(line);
            }

            if (isEventRunning)
            {
                if (line.Contains("[Warning]"))
                {
                    warningCount++;
                }

                if (line.Contains("[Error]"))
                {
                    errorCount++;
                }

                if (line.Contains("объявлены победителями события"))
                {
                    winner = ExtractWinner(line);
                }

                if (line.Contains("утешительную награду: "))
                {
                    consolationReward = ExtractAfterText(line, "утешительную награду: ");
                }
            }

            if (line.Contains(endMarker))
            {
                isEventRunning = false;
            }
        }

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line == null)
            {
                continue;
            }

            if (line.Contains(startMarker))
            {
                isEventRunning = true;
                continue;
            }

            if (line.Contains(endMarker))
            {
                isEventRunning = false;
                break;
            }

            if (isEventRunning && winner != "")
            {
                string pointsStartText = winner + " получили ";
                if (line.Contains(pointsStartText) && line.Contains(" очков события"))
                {
                    winnerPoints = ExtractPoints(line, pointsStartText);
                }

                string itemStartText = winner + " получили ивентовый предмет: ";
                if (line.Contains(itemStartText))
                {
                    eventItem = ExtractAfterText(line, itemStartText);
                }
            }
        }

        string dateText = eventDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

        string report =
            "# Итоги события: Восстание Ледяного Пламени\n\n" +
            $"Дата: {dateText}\n" +
            $"Победитель: {winner}\n" +
            $"Очки победителя: {winnerPoints}\n" +
            $"Ивентовый предмет: {eventItem}\n" +
            $"Утешительная награда Железных волков: {consolationReward}\n" +
            $"Предупреждений во время события: {warningCount}\n" +
            $"Ошибок во время события: {errorCount}";

        return report;
    }

    public static DateTime ParseEventDate(string line)
    {
        string datePart = line.Substring(0, 10);
        DateTime result;
        DateTime.TryParseExact(
            datePart,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out result);
        return result;
    }

    public static string ExtractWinner(string line)
    {
        int messageStart = line.IndexOf("] ") + 2;
        int winnerEnd = line.IndexOf(" объявлены победителями");
        return line.Substring(messageStart, winnerEnd - messageStart);
    }

    public static int ExtractPoints(string line, string startText)
    {
        int start = line.IndexOf(startText) + startText.Length;
        int end = line.IndexOf(" очков", start);
        string numberText = line.Substring(start, end - start);
        return int.Parse(numberText);
    }

    public static string ExtractAfterText(string line, string startText)
    {
        int start = line.IndexOf(startText) + startText.Length;
        return line.Substring(start);
    }
}