namespace ApiRickAndMorty
{
    public class AppController
    {
        public static string BaseUrl = "https://rickandmortyapi.com/api/character";

        public static async Task Run()
        {
            APILoadFavoriteList();
            int min = 0; int max = 10;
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
                    case 1:  await SearchByNameAsync();      break;
                    case 2:  await SearchBySpeciesAsync();   break;
                    case 3:  await SearchByIdAsync();        break;
                    case 4:  await SearchByStatusAsync();    break;
                    case 5:  await SearchByGenderAsync();    break;
                    case 6:  await SearchByTypeAsync();      break;
                    case 7:  await SearchByLocationAsync();  break;
                    case 8:  await SearchByEpisodeAsync();   break;
                    case 9:  ListAllCharacters();            break;
                    case 10: DeleteCharacter();              break;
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
