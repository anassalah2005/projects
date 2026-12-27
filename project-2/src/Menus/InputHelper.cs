namespace CarRentalApp;

public static class InputHelper
{
    public static string? Ask(string question, Func<string, bool> isValid, string error)
    {
        while (true)
        {
            Console.Write(question);
            string? input = Console.ReadLine()?.Trim();

            if (input == null || isValid(input))
            {
                return input;
            }

            Console.WriteLine(error);
        }
    }

    public static int? AskPositiveInt(string question)
    {
        string? input = Ask(question,
            text => int.TryParse(text, out int number) && number > 0,
            "Please enter a whole number greater than 0.");

        return input == null ? null : int.Parse(input);
    }

    public static decimal? AskPrice(string question)
    {
        string? input = Ask(question,
            text => decimal.TryParse(text, out decimal price) && price > 0 && price <= 1000000,
            "Please enter a price between 0 and 1000000.");

        return input == null ? null : decimal.Parse(input);
    }

    public static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        Console.ReadLine();
    }
}