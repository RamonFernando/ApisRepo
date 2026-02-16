namespace ApiCountries
{
    public class ApiSearchByCapital
    {
        public static async Task SearchByCapitalAsync()
        {
            Console.WriteLine("=== Buscar País por Capital ===");
            Console.WriteLine("Ingrese la capital: (Madrid, Paris, etc.)");
            string? capital = Console.ReadLine();
            if (!isValidInputString(capital!))
            {
                Console.WriteLine("La capital no puede estar vacía.");
                PrintPressToContinue();
                return;
            }
            try
            {
                var list = await GetCountriesAsync($"{BaseUrl}/capital/{Uri.EscapeDataString(capital!)}");
                if (list == null || list.Count == 0)
                {
                    Console.WriteLine($"No se encontró país con capital '{capital}'.");
                    PrintPressToContinue();
                    return;
                }
                ShowCountriesCount(list);
                ShowCountry(list);
                AskSaveToFavorites(list);
                PrintPressToContinue();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                PrintPressToContinue();
            }
        }
    }
}
