namespace Exercise16;

class Program
{
    static async Task Main()
    {
        int[] ids = { 1, 50, 100, 101, 500 };
        using HttpClient client = new();
        List<Task<HttpResponseMessage>> tasks = new();
        foreach (int id in ids)
        {
            tasks.Add(client.GetAsync("https://jsonplaceholder.typicode.com/posts/" + id));
        }

        int count = 0;
        try
        {
            HttpResponseMessage[] responses = await Task.WhenAll(tasks);
            for (int i = 0; i < ids.Length; i++)
            {
                Console.WriteLine($"Post {ids[i]}: {(int)responses[i].StatusCode}");
                if (responses[i].IsSuccessStatusCode)
                {
                    count++;
                }
            }

            Console.WriteLine($"Found {count} of 5 posts.");
        }
        finally
        {
            // WhenAll waits for every request, even if a request fails.
            foreach (Task<HttpResponseMessage> task in tasks)
            {
                if (task.IsCompletedSuccessfully)
                {
                    HttpResponseMessage response = await task;
                    response.Dispose();
                }
            }
        }
    }
}
