using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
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
        private string _totalPriceToPayString = "R$ 0,00";

        public List<PaymentOption> AvailablePayments { get; set; } = new();
        public ObservableCollection<PaymentMethodItem> PaymentMethods { get; } = new();

        public SummaryViewModel()
        {
            GeneratePaymentOptionsList();

            // 1º item fixo já conectado ao recálculo automático
            PaymentMethods.Add(new PaymentMethodItem
            {
                CanRemove = false,
                SelectedPaymentItem = AvailablePayments.FirstOrDefault()
            });
        }

        private void GeneratePaymentOptionsList()
        {
            AvailablePayments = EnumExtensions.GetPaymentOptions();
        }

        [RelayCommand]
        private void IncludeNewPaymentMethod()
        {
            PaymentMethods.Add(new PaymentMethodItem
            {
                CanRemove = true,
                SelectedPaymentItem = AvailablePayments.FirstOrDefault(),
            });
        }

        [RelayCommand]
        private void DeletePaymentMethod(PaymentMethodItem item)
        {
            if (item != null && item.CanRemove)
            {
                PaymentMethods.Remove(item);
            }
        }

        [RelayCommand]
        private async Task SaveServiceOrderAndGeneratePDF()
        {
            foreach (var item in PaymentMethods)
            {
                PaymentMethodItem paymentMethodItem = new PaymentMethodItem()
                {
                    SelectedPaymentItem = item.SelectedPaymentItem,
                    Value = item.Value
                };

                ServiceOrder.PaymentMethodItems.Add(paymentMethodItem);
                ServiceOrder.PaymentPrice = item.Value;
            }

            await ServiceOrderViewModel.CreateServiceOrder(ServiceOrder);

            await GenerateServiceOrderPdf.GenerateServiceOrderAsync(ServiceOrder);
        }
    }
}
