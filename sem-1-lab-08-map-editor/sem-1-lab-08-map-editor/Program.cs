using System;
using System.IO;

public enum CellType
{
    Ground,
    Wall,
    Water,
    Lava
}

public struct Position
{
    public int X { get; set; }
    public int Y { get; set; }

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }
}

public struct Cell
{
    public CellType Type { get; set; }

    public Cell(CellType type)
    {
        Type = type;
    }

    public char GetSymbol()
    {
        if (Type == CellType.Wall)
        {
            return '#';
        }

        if (Type == CellType.Water)
        {
            return '~';
        }

        if (Type == CellType.Lava)
        {
            return '^';
        }

        return '.';
    }
}

public struct Player
{
    public Position Position { get; set; }

    public Player(Position position)
    {
        Position = position;
    }
}

public class MapSnapshot
{
    public Cell[,] Cells { get; }
    public Position PlayerPosition { get; }

    public MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
    }
}

public class Map
{
    private Cell[,] _cells;

    public int Width { get; private set; }
    public int Height { get; private set; }
    public Player Player { get; private set; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть положительными.");
        }

        Width = width;
        Height = height;
        _cells = new Cell[height, width];

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                _cells[y, x] = new Cell(CellType.Ground);
            }
        }

        Player = new Player(new Position(0, 0));
    }

    public static Map Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл карты не найден.", filePath);
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            throw new FormatException("Файл карты пуст.");
        }

        string[] sizeParts = lines[0].Split('|');
        if (sizeParts.Length != 2)
        {
            throw new FormatException("Первая строка должна иметь формат width|height.");
        }

        int width;
        int height;
        bool widthOk = int.TryParse(sizeParts[0], out width);
        bool heightOk = int.TryParse(sizeParts[1], out height);

        if (!widthOk || !heightOk || width <= 0 || height <= 0)
        {
            throw new FormatException("Некорректные размеры карты в первой строке.");
        }

        if (lines.Length < height + 1)
        {
            throw new FormatException("Количество строк карты меньше заявленной высоты.");
        }

        Map map = new Map(width, height);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];
            if (row.Length < width)
            {
                throw new FormatException($"Строка {y + 2} короче ширины карты ({width}).");
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                if (symbol == '#')
                {
                    map._cells[y, x] = new Cell(CellType.Wall);
                }
                else if (symbol == 'W' || symbol == '~')
                {
                    map._cells[y, x] = new Cell(CellType.Water);
                }
                else if (symbol == 'L' || symbol == '^')
                {
                    map._cells[y, x] = new Cell(CellType.Lava);
                }
                else if (symbol == 'P')
                {
                    map._cells[y, x] = new Cell(CellType.Ground);
                    map.Player = new Player(new Position(x, y));
                }
                else
                {
                    map._cells[y, x] = new Cell(CellType.Ground);
                }
            }
        }

        return map;
    }

    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < Width && y >= 0 && y < Height;
    }

    public Cell GetCell(int x, int y)
    {
        if (!IsInside(x, y))
        {
            throw new ArgumentOutOfRangeException("Координаты находятся за пределами карты.");
        }

        return _cells[y, x];
    }

    public bool SetCell(int x, int y, CellType type)
    {
        if (!IsInside(x, y))
        {
            return false;
        }

        // Изменяем элемент в массиве напрямую (структура Cell перезаписывается в ячейке)
        _cells[y, x] = new Cell(type);
        return true;
    }

    public bool PlacePlayer(Position position)
    {
        return MovePlayer(position);
    }

    public bool MovePlayer(Position newPosition)
    {
        if (!IsInside(newPosition.X, newPosition.Y))
        {
            return false;
        }

        if (_cells[newPosition.Y, newPosition.X].Type == CellType.Wall)
        {
            return false;
        }

        // Player — структура, поэтому обновляем через присваивание нового значения свойству
        Player updatedPlayer = Player;
        updatedPlayer.Position = newPosition;
        Player = updatedPlayer;

        return true;
    }

    public MapSnapshot CreateSnapshot()
    {
        Cell[,] cellsCopy = CopyCells(_cells);
        return new MapSnapshot(cellsCopy, Player.Position);
    }

    public void Restore(MapSnapshot snapshot)
    {
        if (snapshot == null)
        {
            throw new ArgumentNullException(nameof(snapshot), "Снимок карты не может быть null.");
        }

        // Делаем копию при восстановлении, чтобы дальнейшие правки не испортили сам снимок
        _cells = CopyCells(snapshot.Cells);
        Width = _cells.GetLength(1);
        Height = _cells.GetLength(0);
        Player = new Player(snapshot.PlayerPosition);
    }

    public void Print()
    {
        Console.WriteLine();
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    Console.Write('P');
                }
                else
                {
                    Console.Write(_cells[y, x].GetSymbol());
                }
            }

            Console.WriteLine();
        }
    }

    private static Cell[,] CopyCells(Cell[,] source)
    {
        int rows = source.GetLength(0);
        int cols = source.GetLength(1);
        Cell[,] copy = new Cell[rows, cols];

        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < cols; x++)
            {
                copy[y, x] = source[y, x];
            }
        }

        return copy;
    }
}

public class Program
{
    public static void Main()
    {
        Map map = InitializeMap();
        MapSnapshot? savedSnapshot = null;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n----- Редактор карт -----");
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string? choice = Console.ReadLine();

            if (choice == "1")
            {
                map.Print();
                Console.WriteLine($"Позиция игрока: {map.Player.Position}");
            }
            else if (choice == "2")
            {
                EditCellMenu(map);
            }
            else if (choice == "3")
            {
                MovePlayerMenu(map);
            }
            else if (choice == "4")
            {
                savedSnapshot = map.CreateSnapshot();
                Console.WriteLine("Снимок карты сохранён.");
            }
            else if (choice == "5")
            {
                if (savedSnapshot == null)
                {
                    Console.WriteLine("Снимок ещё не создан.");
                }
                else
                {
                    map.Restore(savedSnapshot);
                    Console.WriteLine("Карта восстановлена из снимка.");
                    map.Print();
                }
            }
            else if (choice == "0")
            {
                isRunning = false;
                Console.WriteLine("Выход из редактора.");
            }
            else
            {
                Console.WriteLine("Неизвестная команда.");
            }
        }
    }

    private static Map InitializeMap()
    {
        Console.WriteLine("1 - Загрузить карту из map.txt");
        Console.WriteLine("2 - Создать новую карту заданного размера");
        Console.Write("> ");

        string? choice = Console.ReadLine();

        if (choice == "2")
        {
            int width = ReadInt("Введите ширину карты: ");
            int height = ReadInt("Введите высоту карты: ");

            if (width > 0 && height > 0)
            {
                Map newMap = new Map(width, height);
                int startX = ReadInt("Начальная координата игрока X: ");
                int startY = ReadInt("Начальная координата игрока Y: ");
                newMap.PlacePlayer(new Position(startX, startY));
                return newMap;
            }

            Console.WriteLine("Некорректные размеры, загружается map.txt.");
        }

        if (File.Exists("map.txt"))
        {
            return Map.Load("map.txt");
        }

        Console.WriteLine("Файл map.txt не найден, создана стандартная карта 10x6.");
        return new Map(10, 6);
    }

    private static void EditCellMenu(Map map)
    {
        int x = ReadInt("Введите координату X: ");
        int y = ReadInt("Введите координату Y: ");

        Console.WriteLine("\nВыберите новый тип клетки:");
        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");
        Console.WriteLine("4 - Лава");
        Console.Write("> ");

        string? typeChoice = Console.ReadLine();
        CellType newType;

        if (typeChoice == "1")
        {
            newType = CellType.Ground;
        }
        else if (typeChoice == "2")
        {
            newType = CellType.Wall;
        }
        else if (typeChoice == "3")
        {
            newType = CellType.Water;
        }
        else if (typeChoice == "4")
        {
            newType = CellType.Lava;
        }
        else
        {
            Console.WriteLine("Неизвестный тип клетки.");
            return;
        }

        if (map.SetCell(x, y, newType))
        {
            Console.WriteLine("Клетка обновлена.");
            map.Print();
        }
        else
        {
            Console.WriteLine("Ошибка: координаты выходят за границы карты.");
        }
    }

    private static void MovePlayerMenu(Map map)
    {
        Console.WriteLine("Введите новые координаты игрока:");
        int x = ReadInt("X: ");
        int y = ReadInt("Y: ");

        if (map.MovePlayer(new Position(x, y)))
        {
            Console.WriteLine($"Игрок перемещён в {map.Player.Position}.");
            map.Print();
        }
        else
        {
            Console.WriteLine("Невозможно переместить игрока: координата вне карты или на клетке стена.");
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