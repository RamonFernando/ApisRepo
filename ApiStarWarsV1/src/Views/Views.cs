namespace Apis
{
    public class Views
    {
        public static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine();
            Console.WriteLine("=== Star Wars API ===");
            Console.WriteLine("1. Buscar por Nombre");
            Console.WriteLine("2. Buscar por Especie");
            Console.WriteLine("3. Buscar por ID");
            Console.WriteLine("4. Buscar por Altura");
            Console.WriteLine("5. Buscar por Género");
            Console.WriteLine("6. Buscar por Masa");
            Console.WriteLine("7. Buscar por Nave");
            Console.WriteLine("8. Listar Personajes Favoritos");
            Console.WriteLine("9. Eliminar Personajes");
            Console.WriteLine("0. Salir");
            Console.Write("Seleccione una opción: ");
        }
        public static void ShowCharactersCount(List<Character> characters)
        {
            if (characters.Count == 1)
                Console.WriteLine($"Se encontró {characters.Count} personaje:");
            
            if(characters.Count > 1)
                Console.WriteLine($"Se encontraron {characters.Count} personajes:");
        }
        public static void ShowCharacter(List<Character> characters)
        {
            Console.Clear();
            Console.WriteLine("\n=== Personajes de Star Wars ===");
            
            Console.WriteLine("===================\n");
            foreach (var character in characters)
            {
                Console.WriteLine(
                $"Name: " + (string.IsNullOrEmpty(character.Name) ? "Unknown" : character.Name) + "\n" +
                $"Height: " + (string.IsNullOrEmpty(character.Height) ? "Unknown" : character.Height) + "\n" +
                $"Mass: " + (string.IsNullOrEmpty(character.Mass) ? "Unknown" : character.Mass) + "\n" +
                $"Hair Color: " + (string.IsNullOrEmpty(character.HairColor) ? "Unknown" : character.HairColor) + "\n" +
                $"Skin Color: " + (string.IsNullOrEmpty(character.SkinColor) ? "Unknown" : character.SkinColor) + "\n" +
                $"Eye Color: " + (string.IsNullOrEmpty(character.EyeColor) ? "Unknown" : character.EyeColor) + "\n" +
                $"Birth Year: " + (string.IsNullOrEmpty(character.BirthYear) ? "Unknown" : character.BirthYear) + "\n" +
                $"Gender: " + (string.IsNullOrEmpty(character.Gender) ? "Unknown" : character.Gender) + "\n"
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
            for(int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine($"{i + 1}º. Personaje");
                Console.WriteLine("--------------------");
                Console.WriteLine(
                $"Name: " + (string.IsNullOrEmpty(characters[i].Name) ? "Unknown" : characters[i].Name) + "\n" +
                $"Height: " + (string.IsNullOrEmpty(characters[i].Height) ? "Unknown" : characters[i].Height) + "\n" +
                $"Mass: " + (string.IsNullOrEmpty(characters[i].Mass) ? "Unknown" : characters[i].Mass) + "\n" +
                $"Hair Color: " + (string.IsNullOrEmpty(characters[i].HairColor) ? "Unknown" : characters[i].HairColor) + "\n" +
                $"Skin Color: " + (string.IsNullOrEmpty(characters[i].SkinColor) ? "Unknown" : characters[i].SkinColor) + "\n" +
                $"Eye Color: " + (string.IsNullOrEmpty(characters[i].EyeColor) ? "Unknown" : characters[i].EyeColor) + "\n" +
                $"Birth Year: " + (string.IsNullOrEmpty(characters[i].BirthYear) ? "Unknown" : characters[i].BirthYear) + "\n" +
                $"Gender: " + (string.IsNullOrEmpty(characters[i].Gender) ? "Unknown" : characters[i].Gender) + "\n"
                );
            }
        }
        public static void ShowCharactersByName(List<Character> characters)
        {
            Console.Clear();
            Console.WriteLine("\n=== Personajes ===");
            Console.WriteLine($"Total Personajes: {characters.Count}");
            Console.WriteLine("===================");
            for(int i = 0; i < characters.Count; i++)
            {
                Console.WriteLine(
                $"{i+1}º: " + (string.IsNullOrEmpty(characters[i].Name) ? "Unknown" : characters[i].Name)
                );
            }
            Console.WriteLine("===================");
        }
        public static void PrintPressToContinue()
        {
            Console.WriteLine("Presiona cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }
}
