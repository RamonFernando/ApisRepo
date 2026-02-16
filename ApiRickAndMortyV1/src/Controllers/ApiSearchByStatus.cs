namespace ApiRickAndMorty
{
    public class ApiSearchByStatus
    {
        public static async Task SearchByStatusAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Estado ===");
            Console.WriteLine("Ingrese el estado: (Alive, Dead, unknown)");
            string? status = Console.ReadLine();

            if (!isValidInputString(status!))
            {
                Console.WriteLine("El estado no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var resp = await GetCharactersAsync($"{BaseUrl}?status={Uri.EscapeDataString(status!)}");
                if (resp?.Results == null || resp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con estado '{status}'.");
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
