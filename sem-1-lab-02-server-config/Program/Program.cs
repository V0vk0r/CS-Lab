namespace ServerConfig
{
    public class Program
    {
        static void Main()
        {
            Console.WriteLine("Добро пожаловать в мастер диагностики сервера!");
            Console.Write("Введите количество игроков на сервере: ");
            int PlayerCounter = 0;
            bool TryPlayerCounter = int.TryParse(Console.ReadLine(), out PlayerCounter);
            Console.Write("Выделенное количество оперативной памяти (ГБ): ");
            int AvailableRAM_Amount = 0;
            bool CheckRAM_Amount = int.TryParse(Console.ReadLine(), out AvailableRAM_Amount);
            Console.Write("Нагрузка на процессор (0 - 200%): ");
            int ServerLoad = 0;
            bool ServerLoadCheck = int.TryParse(Console.ReadLine(), out ServerLoad);
            bool ServerLowLoad = ServerLoad < 100;
            Console.Write("Защищен ли публичный сервер паролем? Ответ (Y - да, остальные символы - нет): ");
            bool PassWordProtected = Console.ReadLine() == "Y";
            if (!TryPlayerCounter)
            {
                if (!CheckRAM_Amount)
                {
                    Console.WriteLine("Ошибка: Неверно введены данные. Количество игроков и оперативной памяти введено некорректно!");
                }
                else
                {
                    Console.WriteLine("Ошибка: Неверно введены данные.Количество игроков введено некорректно!");
                }
            }
        }
        public static int RAM_LoadCheck(int PlayerCounter)
        {
            return 2 + (int)(PlayerCounter / 10D);
        }
        public static string CheckConfiguration(int PlayerCounter, int AvailableRAM_Amount, bool ServerLowLoad, bool PassWordProtected)
        {
            if (PlayerCounter <= 0)
            {
                return "Запуск невозможен: количество игроков должно быть больше нуля.";
            }
            if (AvailableRAM_Amount < 2)
            {
                return "Запуск невозможен: серверу недостаточно оперативной памяти.";
            }
            if (PassWordProtected)
            {
                return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
            }
            if (RAM_LoadCheck(PlayerCounter) > AvailableRAM_Amount)
            {
                return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";
            }
            if (!ServerLowLoad)
            {
                return "Запуск возможен с предупреждением: сервер находится под большой нагрузкой";
            }
            return "Сервер готов к запуску.";
        }
    }
}