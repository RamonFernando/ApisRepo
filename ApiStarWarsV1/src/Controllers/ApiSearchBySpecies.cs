namespace Apis
{
    public class ApiSearchBySpecies
    {
        public static async Task SearchBySpeciesAsync()
        {
            Console.WriteLine("=== Buscar Personajes de Star Wars por Especie ===");
            Console.WriteLine("Ingrese la especie a buscar: (Human, Droid, Wookiee, etc.)");
            string? species = Console.ReadLine();

            if (!isValidInputString(species!))
            {
                Console.WriteLine("La especie no puede estar vacía.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var speciesResp = await GetSpeciesAsync(species!);
                if (speciesResp?.Results == null || speciesResp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontró la especie '{species}'.");
                    PrintPressToContinue();
                    return;
                }

                var characters = new List<Character>();
                foreach (var sp in speciesResp.Results)
                {
                    if (sp.People == null) continue;
                    foreach (var peopleUrl in sp.People)
                    {
                        var c = await GetCharacterByIdOrUrlAsync(peopleUrl);
                        if (c != null) characters.Add(c);
                    }
                }

                if (characters.Count == 0)
                {
                    Console.WriteLine($"No hay personajes de la especie '{species}'.");
                    PrintPressToContinue();
                    return;
                }

                ShowCharactersCount(characters);
                ShowCharacter(characters);
                AskSaveToFavorites(characters, species!);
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
