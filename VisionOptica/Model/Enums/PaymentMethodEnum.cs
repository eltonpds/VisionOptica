using System.ComponentModel;

namespace VisionOptica.Model.Enums
{
    public enum PaymentMethodEnum
    {
        [Description("Dinheiro")]
        Cash,
        [Description("PIX")]
        Pix,
        [Description("Débito")]
        Debit,
        [Description("Crédito")]
        Credit,
        [Description("Carnê")]
        Carne 
    }
}
