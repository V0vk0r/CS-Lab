using System;
using System.IO;

public class Monitor
{
    public const int HistorySize = 20;

    public static int AddMeasurement(int[] history, int count, int newValue)
    {
        if (count < history.Length)
        {
            history[count] = newValue;
            return count + 1;
        }

        // Если массив уже заполнен (20 значений), сдвигаем все элементы влево
        for (int i = 0; i < history.Length - 1; i++)
        {
            history[i] = history[i + 1];
        }

        history[history.Length - 1] = newValue;
        return count;
    }

    public static int[] GetActiveValues(int[] history, int count)
    {
        int[] result = new int[count];

        for (int i = 0; i < count; i++)
        {
            result[i] = history[i];
        }

        return result;
    }

    public static string RenderGraph(int[] values)
    {
        char[] graph = new char[HistorySize];

        if (values == null || values.Length == 0)
        {
            for (int i = 0; i < HistorySize; i++)
            {
                graph[i] = '.';
            }

            return new string(graph);
        }

        int latestValue = values[values.Length - 1];
        int clampedValue = Math.Clamp(latestValue, 0, 100);

        // Ширина графика 20 символов, поэтому 1 символ равен 5%
        int filledColumns = (int)Math.Round(clampedValue / 5.0);

        for (int i = 0; i < HistorySize; i++)
        {
            if (i < filledColumns)
            {
                graph[i] = '#';
            }
            else
            {
                graph[i] = '.';
            }
        }

        return new string(graph);
    }

    public static int GetMin(int[] values)
    {
        if (values == null || values.Length == 0)
        {
            return 0;
        }

        int min = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] < min)
            {
                min = values[i];
            }
        }

        return min;
    }

    public static int GetMax(int[] values)
    {
        if (values == null || values.Length == 0)
        {
            return 0;
        }

        int max = values[0];

        for (int i = 1; i < values.Length; i++)
        {
            if (values[i] > max)
            {
                max = values[i];
            }
        }

        return max;
    }

    public static int GetAverage(int[] values)
    {
        if (values == null || values.Length == 0)
        {
            return 0;
        }

        int sum = 0;

        for (int i = 0; i < values.Length; i++)
        {
            sum += values[i];
        }

        return (int)Math.Round((double)sum / values.Length);
    }
}

public class Program
{
    private static int[] _cpuHistory = new int[Monitor.HistorySize];
    private static int[] _ramHistory = new int[Monitor.HistorySize];
    private static int[] _tempHistory = new int[Monitor.HistorySize];
    private static int _measurementsCount = 0;

    public static void Main()
    {
        Console.WriteLine("----- Мониторинг сервера -----");
        Console.WriteLine("1. Режим реального времени (ServerMonitor)");
        Console.WriteLine("2. Проверка по файлу measurements.txt");
        Console.Write("Выберите режим (по умолчанию 1): ");

        string? choice = Console.ReadLine();

        if (choice == "2")
        {
            RunFromFile("measurements.txt");
            return;
        }

        RunRealtimeMonitor();
    }

    private static void RunRealtimeMonitor()
    {
        ServerMonitor monitor = new ServerMonitor();
        monitor.DataReceived += OnDataReceived;
        monitor.Start();

        Console.WriteLine("Мониторинг запущен. Ожидание данных...");
        Console.WriteLine("Для завершения программы нажмите Enter.");

        Console.ReadLine();
        monitor.Stop();
        Console.WriteLine("Мониторинг остановлен.");
    }

    private static void RunFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine($"Ошибка: файл не найден ({filePath}).");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] parts = line.Split('|');
            if (parts.Length < 3)
            {
                continue;
            }

            int cpu;
            int ram;
            int temp;

            bool cpuOk = int.TryParse(parts[0], out cpu);
            bool ramOk = int.TryParse(parts[1], out ram);
            bool tempOk = int.TryParse(parts[2], out temp);

            if (cpuOk && ramOk && tempOk)
            {
                SaveMeasurement(cpu, ram, temp);
            }
        }

        PrintDashboard(clearConsole: false);
    }

    private static void OnDataReceived(double cpu, double ram, double temperature)
    {
        int cpuRounded = (int)Math.Round(cpu);
        int ramRounded = (int)Math.Round(ram);
        int tempRounded = (int)Math.Round(temperature);

        SaveMeasurement(cpuRounded, ramRounded, tempRounded);
        PrintDashboard(clearConsole: true);
    }

    private static void SaveMeasurement(int cpu, int ram, int temp)
    {
        int newCount = Monitor.AddMeasurement(_cpuHistory, _measurementsCount, cpu);
        Monitor.AddMeasurement(_ramHistory, _measurementsCount, ram);
        Monitor.AddMeasurement(_tempHistory, _measurementsCount, temp);
        _measurementsCount = newCount;
    }

    private static void PrintDashboard(bool clearConsole)
    {
        if (clearConsole)
        {
            Console.Clear();
        }

        int[] cpuValues = Monitor.GetActiveValues(_cpuHistory, _measurementsCount);
        int[] ramValues = Monitor.GetActiveValues(_ramHistory, _measurementsCount);
        int[] tempValues = Monitor.GetActiveValues(_tempHistory, _measurementsCount);

        if (_measurementsCount == 0)
        {
            Console.WriteLine("Данных пока нет.");
            return;
        }

        int currentCpu = cpuValues[cpuValues.Length - 1];
        int currentRam = ramValues[ramValues.Length - 1];
        int currentTemp = tempValues[tempValues.Length - 1];

        string cpuGraph = Monitor.RenderGraph(cpuValues);
        string ramGraph = Monitor.RenderGraph(ramValues);
        string tempGraph = Monitor.RenderGraph(tempValues);

        Console.WriteLine("=========== МОНИТОРИНГ СЕРВЕРА ===========");
        Console.WriteLine($"Записано измерений: {_measurementsCount} / {Monitor.HistorySize}");
        Console.WriteLine();
        Console.WriteLine($"CPU  [{cpuGraph}] {currentCpu,3}%  (мин: {Monitor.GetMin(cpuValues)}%, макс: {Monitor.GetMax(cpuValues)}%, средн: {Monitor.GetAverage(cpuValues)}%)");
        Console.WriteLine($"RAM  [{ramGraph}] {currentRam,3}%  (мин: {Monitor.GetMin(ramValues)}%, макс: {Monitor.GetMax(ramValues)}%, средн: {Monitor.GetAverage(ramValues)}%)");
        Console.WriteLine($"TEMP [{tempGraph}] {currentTemp,3}°C (мин: {Monitor.GetMin(tempValues)}°C, макс: {Monitor.GetMax(tempValues)}°C, средн: {Monitor.GetAverage(tempValues)}°C)");
        Console.WriteLine();
        Console.WriteLine("--- История последних измерений ---");
        Console.WriteLine($"CPU:  {string.Join(" ", cpuValues)}");
        Console.WriteLine($"RAM:  {string.Join(" ", ramValues)}");
        Console.WriteLine($"TEMP: {string.Join(" ", tempValues)}");
        Console.WriteLine("==========================================");

        if (clearConsole)
        {
            Console.WriteLine("Нажмите Enter для остановки мониторинга.");
        }
    }
}