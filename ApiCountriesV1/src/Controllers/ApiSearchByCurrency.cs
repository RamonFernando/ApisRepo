namespace ApiCountries
{
    public class ApiSearchByCurrency
    {
        public static async Task SearchByCurrencyAsync()
        {
            Console.WriteLine("=== Buscar Países por Moneda ===");
            Console.WriteLine("Código de moneda: (EUR, USD, MXN, etc.)");
            string? currency = Console.ReadLine();
            if (!isValidInputString(currency!))
            {
                Console.WriteLine("La moneda no puede estar vacía.");
                PrintPressToContinue();
                return;
            }
            try
            {
                var list = await GetCountriesAsync($"{BaseUrl}/currency/{Uri.EscapeDataString(currency!)}");
                if (list == null || list.Count == 0)
                {
                    Console.WriteLine($"No se encontraron países con moneda '{currency}'.");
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
