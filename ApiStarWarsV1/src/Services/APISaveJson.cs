
namespace Apis
{
    internal class APISaveJson
    {
        public static void APISaveFavoriteList()
        {
            try
            {
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "MyfavoritesCharacters.json");

                var json = JsonSerializer.Serialize(MyFavorites, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(filePath, json);
                // Console.WriteLine("Operacion realizada con exito");
                // Console.WriteLine(json);

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                PrintPressToContinue();
            }
        } // APISaveFavoriteList
    }
}
