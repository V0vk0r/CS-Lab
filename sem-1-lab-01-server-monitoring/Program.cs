using System.IO;
namespace lab;

public class GetServerInfo
{
    public static void Main()
    {
        Console.WriteLine("Provide most recent status.");
        Console.Write("What's the lowest response time? Answer: ");
        string buffer = Console.ReadLine();
        int ServerPing = 0;
        bool IfNotNull = int.TryParse(buffer, out ServerPing);
        if (IfNotNull && ServerPing > 0)
        {
            Console.Write("What's the player count (16 Max)? Answer: ");
            string IfPlayerCount = Console.ReadLine();
            int PlayerCount = 0;
            bool IfNotEmpty = int.TryParse(IfPlayerCount, out PlayerCount);
            if (IfNotEmpty && PlayerCount <= 16 && PlayerCount >= 0)
            {
                Console.Write("What's the Server Load (0-200%)? Answer: ");
                string IfServerCPULoad = Console.ReadLine();
                int ServerCPULoad = 0;
                bool IfServerCPULoaded = int.TryParse(IfServerCPULoad, out ServerCPULoad);

                if (ServerCPULoad <= 200)
                {
                    Console.WriteLine("");
                    Console.WriteLine("------Server Status------");
                    Console.WriteLine($"Ping: {ServerPing} \nCPU Usage: {ServerCPULoad}% \nPlayers: {PlayerCount}");
                    Console.WriteLine("-------------------------");
                }
                else if (ServerCPULoad >= 200)
                {
                    Console.WriteLine("CPU is overloaded. Server shuts down.\nError exit code: 003");
                }
                else
                {
                    Console.WriteLine("Provided data is invalid. CPU Load cannot be negative. Check provided data.\nError exit code: 004");
                }
            }
            else
            {
                Console.WriteLine("Player's list exceeds the setted maximum. Server shutdown and server's security check is recommended.\nError exit code: 002");
            }
        }
        else
        {
            Console.WriteLine("Response time is incorrect. Check provided data)\nError exit code: 001");
        }


    }
}