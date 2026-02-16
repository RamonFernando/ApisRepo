namespace ApiRickAndMorty
{
    public class ApiSearchById
    {
        public static async Task SearchByIdAsync()
        {
            Console.WriteLine("=== Buscar Personaje por ID ===");
            Console.WriteLine("Ingrese el ID (1-826): ");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!) || !int.TryParse(input, out var id) || id < 1)
            {
                Console.WriteLine("ID inválido. Debe ser un número entero positivo.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var character = await GetCharacterByIdAsync(id);
                if (character == null)
                {
                    Console.WriteLine($"No se encontró personaje con ID {id}.");
                    PrintPressToContinue();
                    return;
                }
                ShowCharacter(new List<Character> { character });
                AskSaveToFavorites(new List<Character> { character });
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
