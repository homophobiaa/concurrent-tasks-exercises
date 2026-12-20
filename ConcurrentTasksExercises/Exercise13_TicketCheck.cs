namespace Exercise13;

class Program
{
    static async Task Main()
    {
        Console.Write("Ticket number: ");
        string? input = Console.ReadLine();
        try
        {
            if (int.TryParse(input, out int number))
            {
                Console.WriteLine(await CheckTicketAsync(number));
            }
            else
            {
                Console.WriteLine("Error: Enter a whole ticket number");
            }
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Next, please!");
        }
    }

    static async Task<string> CheckTicketAsync(int number)
    {
        await Task.Delay(500);
        if (number <= 0)
        {
            throw new ArgumentException("Invalid ticket number");
        }

        return $"Ticket {number} is valid";
    }
}
