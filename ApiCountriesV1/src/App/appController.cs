namespace ApiCountries
{
    public class AppController
    {
        public static async Task Run()
        {
            APILoadFavoriteList();
            int min = 0; int max = 8;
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
                    case 1:  await SearchByNameAsync();        break;
                    case 2:  await SearchByRegionAsync();     break;
                    case 3:  await SearchByCapitalAsync();   break;
                    case 4:  await SearchByAlphaCodeAsync();  break;
                    case 5:  await SearchByCurrencyAsync();   break;
                    case 6:  await SearchByLanguageAsync();   break;
                    case 7:  ListAllCountries();              break;
                    case 8:  DeleteCountry();                 break;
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
