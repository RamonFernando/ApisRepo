namespace ApiRickAndMorty
{
    public class ApiDeleteCharacter
    {
        public static void DeleteCharacter()
        {
            Console.Clear();
            Console.WriteLine("=== Eliminar Personaje ===");
            ShowCharactersByName(MyFavorites);
            Console.WriteLine("Ingrese el nombre del personaje a eliminar de favoritos:");
            string? nameToDelete = Console.ReadLine();

            if (!isValidInputString(nameToDelete!))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                PrintPressToContinue();
                return;
            }
            if (!TryDeleteCharacterByName(nameToDelete!))
            {
                Console.WriteLine($"No se encontró el personaje '{nameToDelete}' en la lista de favoritos.");
                PrintPressToContinue();
                return;
            }
            Console.WriteLine($"El personaje '{nameToDelete}' ha sido eliminado de la lista de favoritos.");
            APISaveFavoriteList();
            PrintPressToContinue();
        }

        public static bool TryDeleteCharacterByName(string name)
        {
            if (string.IsNullOrEmpty(name)) return false;
            var c = MyFavorites.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            return c != null && MyFavorites.Remove(c);
        }
    }
}
