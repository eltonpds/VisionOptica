using CommunityToolkit.Mvvm.ComponentModel;
using VisionOptica.Model.Enums;

namespace VisionOptica.Model
{
    public partial class PaymentMethodItem : ObservableObject
    {
        [ObservableProperty]
        private PaymentOption _selectedPaymentItem;

        [ObservableProperty]
        private double _value;

        [ObservableProperty]
        private bool _canRemove;
    }
}
