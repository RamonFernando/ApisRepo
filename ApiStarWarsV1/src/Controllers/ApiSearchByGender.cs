namespace Apis
{
    public class ApiSearchByGender
    {
        public static async Task SearchByGenderAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Género ===");
            Console.WriteLine("Ingrese el género: (Male, Female, unknown, n/a)");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!))
            {
                Console.WriteLine("El género no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var all = await GetAllPeopleAsync();
                var filtered = all.Where(c => c.Gender != null &&
                    c.Gender.Contains(input!, StringComparison.OrdinalIgnoreCase)).ToList();
                if (filtered.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con género '{input}'.");
                    PrintPressToContinue();
                    return;
                }
                ShowCharactersCount(filtered);
                ShowCharacter(filtered);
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
