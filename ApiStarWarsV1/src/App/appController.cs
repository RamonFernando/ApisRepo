
namespace Apis
{
    public class AppController
    {
        // 1. Definir el endpoint de la API
        public static string BaseUrl = "https://swapi.dev/api/people";
            
        // 2. Crear una instancia de HttpClient
        static readonly HttpClient client = new HttpClient();

        public static async Task Run()
        {
            APILoadFavoriteList();
            int min = 0; int max = 9;
            while (true)
            {
                ShowMainMenu();
                string? input = Console.ReadLine();
                if (!isValidInputOption(input!, min, max))
                {
                    Console.WriteLine($"Opción inválida. Debe introducir un número entre {min} y {max}.");
                    PrintPressToContinue();
                    continue;
                }
                int option = int.Parse(input!);
                switch (option)
                {
                    case 1: await SearchByNameAsync(); break;
                    case 2: await SearchBySpeciesAsync(); break;
                    case 3: await SearchByIdAsync(); break;
                    case 4: await SearchByHeightAsync(); break;
                    case 5: await SearchByGenderAsync(); break;
                    case 6: await SearchByMassAsync(); break;
                    case 7: await SearchByStarshipAsync(); break;
                    case 8: ListAllCharacters(); break;
                    case 9: DeleteCharacter(); break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        Environment.Exit(0);
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Intente de nuevo.");
                        break;
                }
            }
        }
    }
}
