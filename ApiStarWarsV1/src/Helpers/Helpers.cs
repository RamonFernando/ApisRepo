namespace Apis
{
    public class Helpers
    {
        public static bool isValidInputOption(string input, int min, int max)
        {
            if (!int.TryParse(input, out int option))
            {
                return false;
            }
            if (option < min || option > max)
            {
                return false;
            }
            return true;
        }

        public static bool isValidInputString(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return false;
            }
            return true;
        }
    }
}
