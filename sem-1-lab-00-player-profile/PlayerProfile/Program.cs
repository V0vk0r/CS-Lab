namespace PlayerProfile
{
    class PlayerProfileCard
    {
        public static void Main()
        {
            Console.WriteLine("Choose your nickname.");
            string nickname = Console.ReadLine();
            Console.WriteLine($"Nice to meet you, {nickname}! Now tell us your age.");
            string buffer = Console.ReadLine();
            int age = 0;
            bool success = int.TryParse(buffer, out age);
            if (success)
            {
                if (age >= 18)
                {
                    Console.WriteLine($"So, you're {nickname} at {age} years old");
                    Console.WriteLine("Tell us more about yourself");
                    string bio = Console.ReadLine();
                    if (nickname != null && age >= 0 && bio != null)
                    {
                        Console.WriteLine("       PLAYER CARD       ");
                        Console.WriteLine("╔══════════════════════╗");
                        Console.WriteLine($"║Nickname: {nickname,-12}║");
                        Console.WriteLine($"║Age: {age,-17}║");
                        Console.WriteLine($"║About: {bio,-15}║");
                        Console.WriteLine("╚══════════════════════╝");
                    }
                    else
                    {
                        Console.WriteLine("╔══════════════════════════════════════╗");
                        Console.WriteLine("║ You must be over 18 to use this app! ║");
                        Console.WriteLine("╚══════════════════════════════════════╝");
                    }
                }
            }
            else
            {
                Console.WriteLine("╔═════════════════════════════╗");
                Console.WriteLine("║ Age must be a valid number! ║");
                Console.WriteLine("╚═════════════════════════════╝");
            }
        }
    }
}