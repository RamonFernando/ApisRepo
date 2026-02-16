namespace ApiCountries
{
    public class ApiSearchByRegion
    {
        public static async Task SearchByRegionAsync()
        {
            Console.WriteLine("=== Buscar Países por Región ===");
            Console.WriteLine("Regiones: Europe, Americas, Asia, Africa, Oceania, Antarctic");
            string? region = Console.ReadLine();
            if (!isValidInputString(region!))
            {
                Console.WriteLine("La región no puede estar vacía.");
                PrintPressToContinue();
                return;
            }
            try
            {
                var list = await GetCountriesAsync($"{BaseUrl}/region/{Uri.EscapeDataString(region!)}");
                if (list == null || list.Count == 0)
                {
                    Console.WriteLine($"No se encontraron países en la región '{region}'.");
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
