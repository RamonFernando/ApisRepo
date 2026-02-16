namespace Apis
{
    public class ApiSearchByStarship
    {
        public static async Task SearchByStarshipAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Nave (Starship) ===");
            Console.WriteLine("Ingrese el nombre de la nave: (Millennium Falcon, X-wing, etc.)");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!))
            {
                Console.WriteLine("El nombre de la nave no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var starshipResp = await GetStarshipsAsync(input!);
                if (starshipResp?.Results == null || starshipResp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontró la nave '{input}'.");
                    PrintPressToContinue();
                    return;
                }

                var characters = new List<Character>();
                foreach (var ship in starshipResp.Results)
                {
                    if (ship.Pilots == null) continue;
                    foreach (var pilotUrl in ship.Pilots)
                    {
                        var c = await GetCharacterByIdOrUrlAsync(pilotUrl);
                        if (c != null) characters.Add(c);
                    }
                }

                if (characters.Count == 0)
                {
                    Console.WriteLine($"No hay personajes que piloteen '{input}'.");
                    PrintPressToContinue();
                    return;
                }

                ShowCharactersCount(characters);
                ShowCharacter(characters);
                AskSaveToFavorites(characters, input!);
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
