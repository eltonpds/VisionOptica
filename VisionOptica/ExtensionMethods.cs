using System.Text.Json;
using VisionOptica.Model;
using System.Globalization;

namespace VisionOptica
{
    public class ExtensionMethods
    {
        public static User GetUserSession()
        {
            string userJson = Preferences.Default.Get("loggedUser", "user");

            if (string.IsNullOrEmpty(userJson))
            {
                return null;
            }

            // Transforma o JSON de volta na classe UserSession
            return JsonSerializer.Deserialize<User>(userJson);

        }

        public static string ReduceFullNameToOnlyTwoWords(string name)
        {
            string[] arrayOfNames = name.Split(separator: " ", options: StringSplitOptions.TrimEntries);

            if (arrayOfNames.Length >= 3)
                return string.Concat(arrayOfNames[0], " ", arrayOfNames[arrayOfNames.Length - 1]);

            else
                return name;
        }

        public static List<T> ReduceEveryNameToTwoWords<T>(List<T> listOfObject) where T: IModificated
        {
            foreach (T item in listOfObject)
            {
                item.ReducedName = ReduceFullNameToOnlyTwoWords(item.Name);
            }

            return listOfObject;
        }

        public static string IfNoNumberReplaceWithNoNumberString(string adressNumber)
        {
            if (int.TryParse(adressNumber, out var number))
            {
                return adressNumber = number.Equals(0) ? adressNumber = "S/N" : adressNumber = number.ToString();
            }
            else
                return adressNumber = "S/N";
        }

        public static string TransformNumbersCulture(double number)
        {
            string numberString = number.ToString("F2", CultureInfo.CurrentCulture);
            return $"R$ {numberString}";
        }
        public static int CreateOrderNumber()
        {
            return Random.Shared.Next(1001, 9999);
        }
    }
}
