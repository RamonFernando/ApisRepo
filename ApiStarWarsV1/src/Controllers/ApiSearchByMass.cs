namespace Apis
{
    public class ApiSearchByMass
    {
        public static async Task SearchByMassAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Masa (kg) ===");
            Console.WriteLine("Ingrese la masa en kg (ej: 77) o rango (ej: 70-80): ");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!))
            {
                Console.WriteLine("La masa no puede estar vacía.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var all = await GetAllPeopleAsync();
                var filtered = FilterByMass(all, input!);
                if (filtered.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes con masa '{input}'.");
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

        static List<Character> FilterByMass(List<Character> list, string input)
        {
            if (input.Contains('-'))
            {
                var parts = input.Split('-');
                if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out var min) && int.TryParse(parts[1].Trim(), out var max))
                    return list.Where(c =>
                    {
                        var m = ParseMass(c.Mass);
                        return m.HasValue && m >= min && m <= max;
                    }).ToList();
            }
            if (int.TryParse(input.Trim(), out var exact))
                return list.Where(c => ParseMass(c.Mass) == exact).ToList();
            return list.Where(c => c.Mass != null && c.Mass.Contains(input, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        static int? ParseMass(string? mass)
        {
            if (string.IsNullOrEmpty(mass)) return null;
            var cleaned = mass.Replace(",", "").Replace(".", "").Trim();
            return int.TryParse(cleaned, out var v) ? v : null;
        }
    }
}
