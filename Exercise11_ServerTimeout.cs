namespace Exercise11;

class Program
{
    static async Task Main()
    {
        Console.Write("Server delay (ms): ");
        if (!int.TryParse(Console.ReadLine(), out int ms) || ms < 0)
        {
            Console.WriteLine("Enter a non-negative number of milliseconds.");
            return;
        }

        Task<string> server = AskServerAsync(ms);
        Task timeout = Task.Delay(2000);
        Task finished = await Task.WhenAny(server, timeout);
        if (finished == timeout)
        {
            Console.WriteLine("Timeout! The server did not answer in 2 seconds.");
        }
        else
        {
            Console.WriteLine($"Answer: {await server}");
        }
    }

    static async Task<string> AskServerAsync(int ms)
    {
        await Task.Delay(ms);
        return "Hello from the server";
    }
}
