namespace ApiRickAndMorty
{
    public class ApiSearchByType
    {
        public static async Task SearchByTypeAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Tipo ===");
            Console.WriteLine("Ingrese el tipo/subtipo: (Humanoid, Parasite, etc.)");
            string? type = Console.ReadLine();

            if (!isValidInputString(type!))
            {
                Console.WriteLine("El tipo no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var resp = await GetCharactersAsync($"{BaseUrl}?type={Uri.EscapeDataString(type!)}");
                if (resp?.Results == null || resp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con tipo '{type}'.");
                    PrintPressToContinue();
                    return;
                }
                ShowCharactersCount(resp.Results);
                ShowCharacter(resp.Results);
                AskSaveToFavorites(resp.Results);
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
