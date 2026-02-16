
namespace Apis
{
    internal class APILoadJson
    {
        public static void APILoadFavoriteList()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyfavoritesCharacters.json");

                if (!File.Exists(filePath))
                {
                    Console.WriteLine("El archivo no existe. Se creará uno nuevo.");
                    File.WriteAllText(filePath, JsonSerializer.Serialize(new List<Character>()));
                    PrintPressToContinue();
                    return;
                }

                var json = File.ReadAllText(filePath);
                var ls_MisItemsLoaded = JsonSerializer.Deserialize<List<Character>>(json) ?? new List<Character>();

                MyFavorites.Clear();
                MyFavorites.AddRange(ls_MisItemsLoaded);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                PrintPressToContinue();
            }
        }
    }
}
