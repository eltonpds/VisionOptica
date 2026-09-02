using CommunityToolkit.Maui.Core.Extensions;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace VisionOptica.Model.Enums
{
    public static class EnumExtensions
    {
        public static string DisplayName(this Enum profileEnums)
        {
            FieldInfo profileEnum = profileEnums.GetType().GetField(profileEnums.ToString());
            DescriptionAttribute atribute = profileEnum.GetCustomAttribute<DescriptionAttribute>();

            // Se houver um apelido, retorna. Se não, retorna o nome original do enum
            return atribute != null ? atribute.Description : profileEnums.ToString();
        }

        public static ObservableCollection<ItemPickerEnum> GetItensForPicker<T>() where T : Enum
        {
            return Enum.GetValues(typeof(T))
                .Cast<T>()
                .Select(e => new ItemPickerEnum
                {
                    Value = e,
                    Description = e.DisplayName()
                })
                .ToObservableCollection();
        }
    }
}
