using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel.ServiceOrderViewModels
{
    [QueryProperty(nameof(ServiceOrderList), "ServiceOrderListSummary")]
    public partial class SummaryViewModel : ObservableObject
    {
        private readonly IServiceOrderService _serviceOrderService;

        private ObservableCollection<ServiceOrderList> _serviceOrderList;

        [ObservableProperty]
        private double _totalPriceToPay;
        [ObservableProperty]
        private string _totalPriceToPayString;
        [ObservableProperty]
        private double _paymentValue;

        public ObservableCollection<ItemPickerEnum> PaymentMethodList { get; set; } = new();
        public ObservableCollection<ItemPickerEnum> PickerEnumList { get; set; } = new();

        public ItemPickerEnum SelectedPickerEnum { get; set; }

        public SummaryViewModel()
        {
        }

        [RelayCommand]
        private async Task GetPaymentMethodPickers()
        {
            PickerEnumList.Clear();

            var items = EnumExtensions.GetItensForPicker<PaymentMethodEnum>();

            foreach (var item in items)
            {
                PickerEnumList.Add(item);
            }

        }
    }
}
