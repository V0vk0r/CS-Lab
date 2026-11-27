using System.Security.Cryptography.X509Certificates;

namespace DraftWorks
{
    class GameProfile
    {
        public static void Main(string[] args)
        {
            Console.Write("What's your name: ");
            string PlayerName = Console.ReadLine();
            Console.WriteLine($"Player's name: {PlayerName}");
        }
    }
}