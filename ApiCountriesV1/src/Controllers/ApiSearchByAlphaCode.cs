namespace ApiCountries
{
    public class ApiSearchByAlphaCode
    {
        public static async Task SearchByAlphaCodeAsync()
        {
            Console.WriteLine("=== Buscar País por Código Alpha ===");
            Console.WriteLine("Código de 2 o 3 letras: (ES, ESP, DE, etc.)");
            string? code = Console.ReadLine();
            if (!isValidInputString(code!))
            {
                Console.WriteLine("El código no puede estar vacío.");
                PrintPressToContinue();
                return;
            }
            try
            {
                var country = await GetCountryByAlphaAsync(code!);
                if (country == null)
                {
                    Console.WriteLine($"No se encontró país con código '{code}'.");
                    PrintPressToContinue();
                    return;
                }
                ShowCountry(new List<Country> { country });
                AskSaveToFavorites(new List<Country> { country });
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
