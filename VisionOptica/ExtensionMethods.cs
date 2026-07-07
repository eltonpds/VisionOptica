using System.Text.Json;
using VisionOptica.Model;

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
    }
}
