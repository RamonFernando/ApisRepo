namespace ApiRickAndMorty
{
    public class ApiSearchByLocation
    {
        public static async Task SearchByLocationAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Ubicación ===");
            Console.WriteLine("Ingrese el nombre de la ubicación: (Earth, Citadel of Ricks, etc.)");
            string? name = Console.ReadLine();

            if (!isValidInputString(name!))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var characters = new List<Character>();
                string? nextUrl = $"name={Uri.EscapeDataString(name!)}";

                while (!string.IsNullOrEmpty(nextUrl))
                {
                    var locResp = await GetLocationsAsync(nextUrl);
                    if (locResp?.Results == null) break;

                    foreach (var loc in locResp.Results)
                    {
                        if (loc.Residents == null) continue;
                        foreach (var residentUrl in loc.Residents)
                        {
                            var c = await GetCharacterByUrlAsync(residentUrl);
                            if (c != null && !characters.Any(x => x.Id == c.Id))
                                characters.Add(c);
                        }
                    }
                    nextUrl = locResp.Info?.Next;
                }

                if (characters.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes en la ubicación '{name}'.");
                    PrintPressToContinue();
                    return;
                }
                ShowCharactersCount(characters);
                ShowCharacter(characters);
                AskSaveToFavorites(characters);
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
