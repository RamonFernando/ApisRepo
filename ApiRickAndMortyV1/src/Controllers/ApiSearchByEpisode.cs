namespace ApiRickAndMorty
{
    public class ApiSearchByEpisode
    {
        public static async Task SearchByEpisodeAsync()
        {
            Console.WriteLine("=== Buscar Personajes por Episodio ===");
            Console.WriteLine("Ingrese nombre (Pilot) o código (S01E01): ");
            string? input = Console.ReadLine();

            if (!isValidInputString(input!))
            {
                Console.WriteLine("La entrada no puede estar vacía.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var characters = new List<Character>();
                string query = input!.Contains("S") && input.Contains("E")
                    ? $"episode={Uri.EscapeDataString(input)}"
                    : $"name={Uri.EscapeDataString(input)}";
                string? nextUrl = query;

                while (!string.IsNullOrEmpty(nextUrl))
                {
                    var epResp = await GetEpisodesAsync(nextUrl);
                    if (epResp?.Results == null) break;

                    foreach (var ep in epResp.Results)
                    {
                        if (ep.Characters == null) continue;
                        foreach (var charUrl in ep.Characters)
                        {
                            var c = await GetCharacterByUrlAsync(charUrl);
                            if (c != null && !characters.Any(x => x.Id == c.Id))
                                characters.Add(c);
                        }
                    }
                    nextUrl = epResp.Info?.Next;
                }

                if (characters.Count == 0)
                {
                    Console.WriteLine($"No se encontraron personajes en el episodio '{input}'.");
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
