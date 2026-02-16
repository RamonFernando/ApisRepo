namespace ApiCountries
{
    public class ApiSearchByLanguage
    {
        public static async Task SearchByLanguageAsync()
        {
            Console.WriteLine("=== Buscar Países por Idioma ===");
            Console.WriteLine("Código de idioma ISO 639-1: (spa, eng, fra, deu, etc.)");
            string? lang = Console.ReadLine();
            if (!isValidInputString(lang!))
            {
                Console.WriteLine("El idioma no puede estar vacío.");
                PrintPressToContinue();
                return;
            }
            try
            {
                var list = await GetCountriesAsync($"{BaseUrl}/lang/{Uri.EscapeDataString(lang!)}");
                if (list == null || list.Count == 0)
                {
                    Console.WriteLine($"No se encontraron países con idioma '{lang}'.");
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
