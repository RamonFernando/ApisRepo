
namespace Apis
{
    public static class ApiSearchByName
    {
        public static async Task SearchByNameAsync()
        {
            Console.WriteLine("=== Buscar Personaje de Star Wars por Nombre ===");
            Console.WriteLine("Ingrese el nombre del personaje a buscar: (Luke Skywalker, Darth Vader, etc.)");
            string? name = Console.ReadLine();

            if (!isValidInputString(name!))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
            SWAPIResponse? apiResponse = await GetCharactersAsync($"{BaseUrl}?search={name}");
            
            // 8. Validar los datos obtenidos (null, listas vacías, etc.)
            if (apiResponse == null || apiResponse.Results == null || apiResponse.Results.Count == 0)
            {
                Console.WriteLine($"No se encontró ningún personaje con el nombre '{name}'.");
                PrintPressToContinue();
                return;
            }

            List<Character> characters = apiResponse.Results;
            ShowCharactersCount(characters);
            ShowCharacter(characters);
            AskSaveToFavorites(characters, name!);
            PrintPressToContinue();
            
            } catch (Exception ex)
            {
                // 10. Manejo de errores
                Console.WriteLine($"Error de respuesta: {ex.Message}");
                PrintPressToContinue();
                return;
            }
        }

        public static bool TryAddRangeCharacter(List<Character> item, List<Character> favorites)
        {
            if (item == null || favorites == null) return false;
            if (!item.Any()) return false;
            favorites.AddRange(item);
            return true;
        }

        public static bool ExistCharacter(string name, List<Character> favorites)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return favorites.Any(d =>
                !string.IsNullOrEmpty(d.Name) &&
                d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>Pregunta al usuario si desea guardar los personajes en favoritos. Usado por varios filtros.</summary>
        public static void AskSaveToFavorites(List<Character> characters, string label)
        {
            Console.WriteLine($"¿Desea guardar en favoritos? (s/n): ");
            string? saveInput = Console.ReadLine()?.Trim().ToLower();
            if (saveInput != "n" && saveInput != "s")
            {
                Console.WriteLine("Carácter no válido. Debe ingresar 's' o 'n'.");
                return;
            }
            if (string.IsNullOrEmpty(saveInput) || saveInput == "n")
            {
                Console.WriteLine($"No se guardó en la lista de favoritos.");
                return;
            }
            foreach (var c in characters)
            {
                if (string.IsNullOrEmpty(c.Name)) continue;
                if (ExistCharacter(c.Name, MyFavorites))
                {
                    Console.WriteLine($"'{c.Name}' ya está en favoritos.");
                    continue;
                }
                TryAddRangeCharacter(new List<Character> { c }, MyFavorites);
            }
            APISaveFavoriteList();
            ShowCharactersByName(MyFavorites);
            Console.WriteLine("Se guardó en favoritos.");
        }
    }
}
