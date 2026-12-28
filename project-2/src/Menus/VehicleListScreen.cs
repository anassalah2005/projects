namespace CarRentalApp;

// Shows the vehicles page by page. Used by the manager and the customer menus.
public static class VehicleListScreen
{
    private const int PageSize = 5;

    public static async Task ShowAsync(IVehicleService vehicleService)
    {
        int page = 1;
        bool running = true;

        do
        {
            int count = await vehicleService.CountAsync();

            if (count == 0)
            {
                Console.WriteLine("No vehicles found.");
                InputHelper.Pause();
                return;
            }

            int totalPages = (int)Math.Ceiling(count / (double)PageSize);
            page = Math.Clamp(page, 1, totalPages);

            foreach (Vehicle vehicle in await vehicleService.GetPageAsync(page, PageSize))
            {
                Console.WriteLine();
                vehicle.DisplayInfo();
            }

            Console.WriteLine($"\nPage {page} of {totalPages} ({count} vehicles)");

            string? choice = InputHelper.Ask("n = next, p = previous, b = back: ",
                text => text.ToLower() is "n" or "p" or "b", "Type n, p or b.");

            switch (choice?.ToLower())
            {
                case "n":
                    if (page == totalPages) Console.WriteLine("This is the last page.");
                    page++;
                    break;

                case "p":
                    if (page == 1) Console.WriteLine("This is the first page.");
                    page--;
                    break;

                default:
                    running = false;
                    break;
            }
        } while (running);
    }
}
