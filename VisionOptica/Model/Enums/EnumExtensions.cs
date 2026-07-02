using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VisionOptica.Model.Enums
{
    public static class EnumExtensions
    {
        public static string DisplayName(this Enum profileEnums)
        {
            FieldInfo profileEnum = profileEnums.GetType().GetField(profileEnums.ToString());
            DisplayAttribute atribute = profileEnum.GetCustomAttribute<DisplayAttribute>();

            // Se houver um apelido, retorna. Se não, retorna o nome original do enum
            return atribute != null ? atribute.Name : profileEnums.ToString();
        }
    }
}
