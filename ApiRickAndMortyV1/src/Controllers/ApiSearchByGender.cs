namespace ApiRickAndMorty
{
    public class ApiSearchByGender
    {
        public static async Task SearchByGenderAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Género ===");
            Console.WriteLine("Ingrese el género: (Female, Male, Genderless, unknown)");
            string? gender = Console.ReadLine();

            if (!isValidInputString(gender!))
            {
                Console.WriteLine("El género no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var resp = await GetCharactersAsync($"{BaseUrl}?gender={Uri.EscapeDataString(gender!)}");
                if (resp?.Results == null || resp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con género '{gender}'.");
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
