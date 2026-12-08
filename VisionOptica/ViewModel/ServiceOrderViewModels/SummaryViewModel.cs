using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.PdfGenerater;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel.ServiceOrderViewModels
{
    [QueryProperty(nameof(ServiceOrder), "ServiceOrderSummary")]
    public partial class SummaryViewModel : ObservableObject
    {
        private readonly IServiceOrderService _serviceOrderService;

        [ObservableProperty]
        private ServiceOrder _serviceOrder;

        [ObservableProperty]
        private double _totalPriceToPay;
        [ObservableProperty]
        private string _totalPriceToPayString;
        [ObservableProperty]
        private double _paymentValue;

        public ObservableCollection<ItemPickerEnum> PaymentMethodList { get; set; } = new();
        public ObservableCollection<ItemPickerEnum> PickerEnumList { get; set; } = new();

        public ItemPickerEnum SelectedPickerEnum { get; set; }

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

        [RelayCommand]
        private async Task GenerateServiceOrderPDF()
        {
            await GenerateServiceOrderPdf.GenerateServiceOrderAsync(ServiceOrder);
        }
    }
}
