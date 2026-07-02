using System.ComponentModel.DataAnnotations;

namespace VisionOptica.Model.Enums
{
    public enum ProfileEnum
    {
        [Display(Name = "Administrador")]
        Admin,
        [Display(Name = "Padrão")]
        Common
    }
}
