namespace ApiRickAndMorty
{
    public class Views
    {
        public static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("=== Rick and Morty API ===");
            Console.WriteLine("1. Buscar por Nombre");
            Console.WriteLine("2. Buscar por Especie");
            Console.WriteLine("3. Buscar por ID");
            Console.WriteLine("4. Buscar por Estado (Alive/Dead)");
            Console.WriteLine("5. Buscar por Género");
            Console.WriteLine("6. Buscar por Tipo");
            Console.WriteLine("7. Buscar por Ubicación");
            Console.WriteLine("8. Buscar por Episodio");
            Console.WriteLine("9. Listar Personajes Favoritos");
            Console.WriteLine("10. Eliminar Personajes");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }

        public static void ShowCharactersCount(List<Character> characters)
        {
            if (characters.Count == 1)
                Console.WriteLine($"Se encontró {characters.Count} personaje:");
            else
                Console.WriteLine($"Se encontraron {characters.Count} personajes:");
        }

        public static void ShowCharacter(List<Character> characters)
        {
            Console.Clear();
            Console.WriteLine("\n=== Personajes de Rick and Morty ===");
            Console.WriteLine("===================\n");
            foreach (var c in characters)
            {
                Console.WriteLine(
                    $"ID: {c.Id}\n" +
                    $"Name: {(string.IsNullOrEmpty(c.Name) ? "Unknown" : c.Name)}\n" +
                    $"Status: {(string.IsNullOrEmpty(c.Status) ? "Unknown" : c.Status)}\n" +
                    $"Species: {(string.IsNullOrEmpty(c.Species) ? "Unknown" : c.Species)}\n" +
                    $"Type: {(string.IsNullOrEmpty(c.Type) ? "Unknown" : c.Type)}\n" +
                    $"Gender: {(string.IsNullOrEmpty(c.Gender) ? "Unknown" : c.Gender)}\n" +
                    $"Origin: {(c.Origin?.Name ?? "Unknown")}\n" +
                    $"Location: {(c.Location?.Name ?? "Unknown")}\n"
                );
            }
            Console.WriteLine($"Total Personajes: {characters.Count}");
            Console.WriteLine("===================\n");
        }

        public static void ShowCharactersFavorites(List<Character> characters)
        {
            Console.Clear();
            Console.WriteLine("\n=== Personajes Favoritos ===");
            Console.WriteLine($"Total Personajes: {characters.Count}");
            Console.WriteLine("===================\n");
            for (int i = 0; i < characters.Count; i++)
            {
                var c = characters[i];
                Console.WriteLine($"{i + 1}º. Personaje");
                Console.WriteLine("--------------------");
                Console.WriteLine(
                    $"Name: {(string.IsNullOrEmpty(c.Name) ? "Unknown" : c.Name)}\n" +
                    $"Status: {(string.IsNullOrEmpty(c.Status) ? "Unknown" : c.Status)}\n" +
                    $"Species: {(string.IsNullOrEmpty(c.Species) ? "Unknown" : c.Species)}\n" +
                    $"Gender: {(string.IsNullOrEmpty(c.Gender) ? "Unknown" : c.Gender)}\n"
                );
            }
        }

        public static void ShowCharactersByName(List<Character> characters)
        {
            Console.Clear();
            Console.WriteLine("\n=== Personajes ===");
            Console.WriteLine($"Total Personajes: {characters.Count}");
            Console.WriteLine("===================");
            for (int i = 0; i < characters.Count; i++)
                Console.WriteLine($"{i + 1}º: {(string.IsNullOrEmpty(characters[i].Name) ? "Unknown" : characters[i].Name)}");
            Console.WriteLine("===================");
        }

        public static void PrintPressToContinue()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
