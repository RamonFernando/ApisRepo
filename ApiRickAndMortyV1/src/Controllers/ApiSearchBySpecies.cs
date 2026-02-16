namespace ApiRickAndMorty
{
    public class ApiSearchBySpecies
    {
        public static async Task SearchBySpeciesAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Especie ===");
            Console.WriteLine("Ingrese la especie: (Human, Alien, Robot, etc.)");
            string? species = Console.ReadLine();

            if (!isValidInputString(species!))
            {
                Console.WriteLine("La especie no puede estar vacía.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var resp = await GetCharactersAsync($"{BaseUrl}?species={Uri.EscapeDataString(species!)}");
                if (resp?.Results == null || resp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes de la especie '{species}'.");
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
