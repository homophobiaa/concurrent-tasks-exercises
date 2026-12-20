namespace Exercise12;

class Program
{
    static async Task Main()
    {
        Console.Write("Timeout (ms): ");
        if (!int.TryParse(Console.ReadLine(), out int ms) || ms < 0)
        {
            Console.WriteLine("Enter a non-negative number of milliseconds.");
            return;
        }

        using HttpClient client = new() { Timeout = Timeout.InfiniteTimeSpan };
        using CancellationTokenSource cancellation = new();
        const string url = "https://jsonplaceholder.typicode.com/photos";
        Task<string> download = client.GetStringAsync(url, cancellation.Token);
        Task delay = Task.Delay(ms);

        if (await Task.WhenAny(download, delay) == delay)
        {
            Console.WriteLine($"Timeout! No answer in {ms} ms.");
            cancellation.Cancel();
            try
            {
                await download;
            }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            {
                // Observe the canceled request before disposing the client.
            }
            catch (HttpRequestException)
            {
                // The request can fail at the same time as the timeout.
            }

            return;
        }

        try
        {
            await download;
            Console.WriteLine("Download finished in time.");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
