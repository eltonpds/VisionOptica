using System.Text.Json;
using VisionOptica.Model;
using System.Globalization;

namespace VisionOptica
{
    public class ExtensionMethods
    {
        public static string ReduceFullNameToOnlyTwoWords(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;

            var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length <= 2)
                return string.Join(" ", parts);

            var result = new List<string>();

            result.Add(parts[0]);

            for (int i = 1; i < parts.Length - 1; i++)
            {
                result.Add($"{char.ToUpper(parts[i][0])}.");
            }

            result.Add(parts[^1]);

            return string.Join(" ", result);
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
            if (double.TryParse(number.ToString(), out double result))
            {
                string numberString = number.ToString("F2", CultureInfo.CurrentCulture);
                return $"R$ {numberString}";
            }
            return string.Empty;
        }
        public static int CreateOrderNumber()
        {
            return Random.Shared.Next(0000, 9999);
        }
    }
}
