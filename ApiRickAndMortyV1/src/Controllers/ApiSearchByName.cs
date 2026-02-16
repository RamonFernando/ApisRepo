namespace ApiRickAndMorty
{
    public static class ApiSearchByName
    {
        public static async Task SearchByNameAsync()
        {
            Console.WriteLine("=== Buscar Personaje por Nombre ===");
            Console.WriteLine("Ingrese el nombre: (Rick, Morty, etc.)");
            string? name = Console.ReadLine();

            if (!isValidInputString(name!))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PrintPressToContinue();
                return;
            }

            try
            {
                var resp = await GetCharactersAsync($"{BaseUrl}?name={Uri.EscapeDataString(name!)}");
                if (resp?.Results == null || resp.Results.Count == 0)
                {
                    Console.WriteLine($"No se encontró personaje con el nombre '{name}'.");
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

        public static bool TryAddRangeCharacter(List<Character> item, List<Character> favorites)
        {
            if (item == null || favorites == null || !item.Any()) return false;
            favorites.AddRange(item);
            return true;
        }

        public static bool ExistCharacter(string name, List<Character> favorites)
        {
            if (string.IsNullOrEmpty(name)) return false;
            return favorites.Any(c => !string.IsNullOrEmpty(c.Name) && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        public static void AskSaveToFavorites(List<Character> characters)
        {
            Console.WriteLine("¿Desea guardar en favoritos? (s/n): ");
            string? saveInput = Console.ReadLine()?.Trim().ToLower();
            if (saveInput != "n" && saveInput != "s")
            {
                Console.WriteLine("Carácter no válido. Debe ingresar 's' o 'n'.");
                return;
            }
            if (string.IsNullOrEmpty(saveInput) || saveInput == "n")
            {
                Console.WriteLine("No se guardó en la lista de favoritos.");
                return;
            }
            foreach (var c in characters)
            {
                if (string.IsNullOrEmpty(c.Name)) continue;
                if (ExistCharacter(c.Name, MyFavorites)) { Console.WriteLine($"'{c.Name}' ya está en favoritos."); continue; }
                TryAddRangeCharacter(new List<Character> { c }, MyFavorites);
            }
            APISaveFavoriteList();
            ShowCharactersByName(MyFavorites);
            Console.WriteLine("Se guardó en favoritos.");
        }
    }
}
