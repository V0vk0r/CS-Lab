using System;
using System.IO;

public class Character
{
    private readonly string _name;
    private readonly string _characterClass;
    private readonly int _maxHealth;

    public string Name
    {
        get { return _name; }
    }

    public string CharacterClass
    {
        get { return _characterClass; }
    }

    public int MaxHealth
    {
        get { return _maxHealth; }
    }

    public int Health { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }

    public int ExperienceForNextLevel
    {
        get { return Level * 100; }
    }

    public Character(string name, int maxHealth)
        : this(name, "Adventurer", maxHealth, 1, 0, 0, 10, 5)
    {
    }

    public Character(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Имя персонажа не может быть пустым.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(characterClass))
        {
            throw new ArgumentException("Класс персонажа не может быть пустым.", nameof(characterClass));
        }

        if (maxHealth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxHealth), "Максимальное здоровье должно быть больше нуля.");
        }

        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level), "Уровень персонажа не может быть меньше 1.");
        }

        if (experience < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(experience), "Опыт не может быть отрицательным.");
        }

        if (gold < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(gold), "Количество золота не может быть отрицательным.");
        }

        if (strength < 0 || defense < 0)
        {
            throw new ArgumentOutOfRangeException("Характеристики силы и защиты не могут быть отрицательными.");
        }

        _name = name;
        _characterClass = characterClass;
        _maxHealth = maxHealth;

        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public static Character Load(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл персонажа не найден.", filePath);
        }
        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0 || string.IsNullOrWhiteSpace(lines[0]))
        {
            throw new FormatException("Файл персонажа пуст.");
        }
        string[] parts = lines[0].Split('|');
        if (parts.Length != 8)
        {
            throw new FormatException("Неверный формат строки персонажа. Ожидается 8 значений через '|'.");
        }
        string name = parts[0].Trim();
        string characterClass = parts[1].Trim();
        int maxHealth;
        int level;
        int experience;
        int gold;
        int strength;
        int defense;
        bool maxHealthOk = int.TryParse(parts[2], out maxHealth);
        bool levelOk = int.TryParse(parts[3], out level);
        bool expOk = int.TryParse(parts[4], out experience);
        bool goldOk = int.TryParse(parts[5], out gold);
        bool strOk = int.TryParse(parts[6], out strength);
        bool defOk = int.TryParse(parts[7], out defense);

        if (!maxHealthOk || !levelOk || !expOk || !goldOk || !strOk || !defOk)
        {
            throw new FormatException("Числовые характеристики персонажа содержат некорректные данные.");
        }

        return new Character(name, characterClass, maxHealth, level, experience, gold, strength, defense);
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Получаемый урон не может быть отрицательным.");
        }

        if (damage >= Health)
        {
            Health = 0;
        }
        else
        {
            Health -= damage;
        }
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Количество лечения не может быть отрицательным.");
        }

        if (Health + amount > _maxHealth)
        {
            Health = _maxHealth;
        }
        else
        {
            Health += amount;
        }
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Получаемый опыт не может быть отрицательным.");
        }

        Experience += amount;
    }

    public void LevelUp()
    {
        int requiredExperience = ExperienceForNextLevel;
        if (Experience < requiredExperience)
        {
            throw new InvalidOperationException(
                $"Недостаточно опыта для повышения уровня (требуется {requiredExperience}, сейчас {Experience}).");
        }

        Experience -= requiredExperience;
        Level++;
        Strength += 2;
        Defense += 1;
        Health = _maxHealth;
    }

    public void AddGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Получаемое золото не может быть отрицательным.");
        }

        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Сумма траты золота не может быть отрицательной.");
        }

        if (amount > Gold)
        {
            throw new InvalidOperationException(
                $"Недостаточно золота (требуется {amount}, в наличии {Gold}).");
        }

        Gold -= amount;
    }

    public void PrintInfo()
    {
        Console.WriteLine("\n===== Карточка персонажа =====");
        Console.WriteLine($"Имя:        {Name}");
        Console.WriteLine($"Класс:      {CharacterClass}");
        Console.WriteLine($"Уровень:    {Level}");
        Console.WriteLine($"Опыт:       {Experience} / {ExperienceForNextLevel}");
        Console.WriteLine($"Здоровье:   {Health} / {MaxHealth}");
        Console.WriteLine($"Золото:     {Gold}");
        Console.WriteLine($"Сила:       {Strength}");
        Console.WriteLine($"Защита:     {Defense}");
        Console.WriteLine("==============================");
    }
}

public class Program
{
    public static void Main()
    {
        Character player;

        if (File.Exists("character.txt"))
        {
            player = Character.Load("character.txt");
        }
        else
        {
            Console.WriteLine("Файл character.txt не найден, создан персонаж по умолчанию.");
            player = new Character("Aria", 100);
        }

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine("\n----- Управление персонажем -----");
            Console.WriteLine("1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Получить золото");
            Console.WriteLine("6 - Потратить золото");
            Console.WriteLine("7 - Повысить уровень");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string? choice = Console.ReadLine();

            try
            {
                if (choice == "1")
                {
                    player.PrintInfo();
                }
                else if (choice == "2")
                {
                    int damage = ReadInt("Введите количество полученного урона: ");
                    player.TakeDamage(damage);
                    Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {player.Health}/{player.MaxHealth}.");
                }
                else if (choice == "3")
                {
                    int healAmount = ReadInt("Введите количество восстанавливаемого здоровья: ");
                    player.Heal(healAmount);
                    Console.WriteLine($"Здоровье восстановлено. Текущее здоровье: {player.Health}/{player.MaxHealth}.");
                }
                else if (choice == "4")
                {
                    int exp = ReadInt("Введите количество полученного опыта: ");
                    player.GainExperience(exp);
                    Console.WriteLine($"Получено {exp} опыта. Текущий опыт: {player.Experience}/{player.ExperienceForNextLevel}.");
                }
                else if (choice == "5")
                {
                    int gold = ReadInt("Введите количество полученного золота: ");
                    player.AddGold(gold);
                    Console.WriteLine($"Получено {gold} золота. Текущее золото: {player.Gold}.");
                }
                else if (choice == "6")
                {
                    int cost = ReadInt("Введите количество золота для траты: ");
                    player.SpendGold(cost);
                    Console.WriteLine($"Потрачено {cost} золота. Осталось золота: {player.Gold}.");
                }
                else if (choice == "7")
                {
                    player.LevelUp();
                    Console.WriteLine($"Уровень повышен! Новый уровень: {player.Level}.");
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