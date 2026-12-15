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
        private string _totalPriceToPayString = "R$ 0,00";

        public List<PaymentOption> AvailablePayments { get; set; } = new();
        public ObservableCollection<PaymentMethodItem> PaymentMethods { get; } = new();

        [ObservableProperty]
        private DateTime? _selectedDate;

        [ObservableProperty]
        private DateTime? _minDate = new DateTime(2020, 1, 1);

        [ObservableProperty]
        private DateTime? _maxDate = DateTime.Now;

        [RelayCommand]
        void ClearDate() => SelectedDate = null;

        public SummaryViewModel(IServiceOrderService serviceOrderService)
        {
            _serviceOrderService = serviceOrderService;
            GeneratePaymentOptionsList();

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
            try
            {
                foreach (var item in PaymentMethods)
                {
                    PaymentOption paymentMethod = new PaymentOption()
                    {
                        Description = item.SelectedPaymentItem.Description,
                        Value = item.Value
                    };

                    ServiceOrder.EmissionDate = (SelectedDate is null ? DateTime.Now : SelectedDate.Value);
                    ServiceOrder.PaymentOptions.Add(paymentMethod);
                    ServiceOrder.PaymentPrice = item.Value;
                }

                await _ceateServiceOrderAsync(ServiceOrder);

                await GenerateServiceOrderPdf.GenerateServiceOrderAsync(ServiceOrder);

                await Shell.Current.GoToAsync("//serviceOrderView", animate: true);
            }
            catch
            {
                await Shell.Current.DisplayAlertAsync("Erro", "Por favor selecione ao menos 1 Forma de Pagamento", "Fechar");
            }
        }

        private async Task _ceateServiceOrderAsync(ServiceOrder serviceOrder)
        {
            try
            {
                await _serviceOrderService.InitializeAsync();

                serviceOrder.OrderNumber = await _serviceOrderService.GenerateAndVerifyIfServiceOrderNumberExistsAsync();

                await _serviceOrderService.CreateServiceOrderAsync(serviceOrder);
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }
    }
}
