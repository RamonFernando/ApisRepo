namespace Apis
{
    public class ApiSearchByHeight
    {
        public static async Task SearchByHeightAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Altura (cm) ===");
            Console.WriteLine("Ingrese la altura en cm (ej: 172) o rango (ej: 170-180): ");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!))
            {
                Console.WriteLine("La altura no puede estar vacía.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var all = await GetAllPeopleAsync();
                var filtered = FilterByHeight(all, input!);
                if (filtered.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con altura '{input}'.");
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

        static List<Character> FilterByHeight(List<Character> list, string input)
        {
            if (input.Contains('-'))
            {
                var parts = input.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out var min) && int.TryParse(parts[1].Trim(), out var max))
                    return list.Where(c => int.TryParse(c.Height?.Replace("unknown", ""), out var h) && h >= min && h <= max).ToList();
            }
            if (int.TryParse(input.Trim(), out var exact))
                return list.Where(c => int.TryParse(c.Height?.Replace("unknown", ""), out var h) && h == exact).ToList();
            return list.Where(c => c.Height != null && c.Height.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
