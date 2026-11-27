using System.IO;
namespace lab;

public class GetServerInfo
{
    public static void Main()
    {
        Console.WriteLine("Provide most recent status.");
        Console.WriteLine("What's the lowest response time?");
        string buffer = Console.ReadLine();
        int ServerPing = 0;
        bool IfNotNull = int.TryParse(buffer, out ServerPing);
        if (IfNotNull)
        {
            Console.WriteLine("What's the player count? (16 Max)");
            string IfPlayerCount = Console.ReadLine();
            int PlayerCount = 0;
            bool IfNotEmpty = int.TryParse(IfPlayerCount, out PlayerCount);
            Console.WriteLine("What's the Server Load? (0-200%)");
            string IfServerCPULoad = Console.ReadLine();
            int ServerCPULoad = 0;
            bool IfServerCPULoaded = int.TryParse(IfServerCPULoad, out ServerCPULoad);

            if (IfNotEmpty && PlayerCount <= 16 && PlayerCount >= 0 && ServerCPULoad <= 200 && ServerCPULoad >= 0)
            {
                Console.WriteLine($"Ping: {ServerPing} \t CPU Usage: {ServerCPULoad}% \t Players: {PlayerCount}");
            }
            else
            {
                Console.WriteLine("You've entered invalid data, make sure to follow instructions.");
            }
        }
        else
        {
            Console.WriteLine("Response time cannot be empty (if server is running)\t Error exit code: 001");
        }


    }
}