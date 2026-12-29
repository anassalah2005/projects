using System.Globalization;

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

    public static int? AskRentalDays(string question)
    {
        string? input = Ask(question,
            text => int.TryParse(text, out int days) && Rental.IsValidDays(days),
            $"Please enter a number of days between 1 and {Rental.MaxDays}.");

        return input == null ? null : int.Parse(input);
    }

    public static decimal? AskPrice(string question)
    {
        string? input = Ask(question,
            text => TryParsePrice(text, out decimal price) && Vehicle.IsValidPrice(price),
            $"Please enter a price between {Vehicle.MinPricePerDay} and {Vehicle.MaxPricePerDay}, for example 40.50 (no commas).");

        if (input == null) return null;

        TryParsePrice(input, out decimal result);
        return result;
    }

    // Only digits and a dot are allowed, so "40,5" is refused and not read as 405.
    private static bool TryParsePrice(string text, out decimal price)
    {
        return decimal.TryParse(text, NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out price);
    }

    public static void Pause()
    {
        Console.Write("\nPress Enter to continue...");
        Console.ReadLine();
    }
}