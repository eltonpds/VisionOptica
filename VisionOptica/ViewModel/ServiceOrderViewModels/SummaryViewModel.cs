using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.PdfGenerater;
using VisionOptica.Security;
using VisionOptica.Services.PaymentOptionsServices;
using VisionOptica.Services.ServiceOrderItemsServices;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel.ServiceOrderViewModels
{
    [QueryProperty(nameof(ServiceOrder), "ServiceOrderSummary")]
    public partial class SummaryViewModel : ObservableObject, IQueryAttributable
    {
        private readonly IServiceOrderService _serviceOrderService;
        private readonly IServiceOrderItemsService _serviceOrderItemsService;
        private readonly IPaymentOptionsService _paymentOptionService;

        [ObservableProperty]
        private ServiceOrder _serviceOrder;

        [ObservableProperty]
        private double _totalPriceToPay;

        [ObservableProperty]
        private string _totalPriceToPayString = "R$ 0,00";

        public List<PaymentOption> AvailablePayments { get; set; } = new();
        public ObservableCollection<PaymentMethodItem> PaymentMethods { get; } = new();

        [ObservableProperty]
        private double _discountPrice;

        [ObservableProperty]
        private DateTime? _selectedDate;

        [ObservableProperty]
        private DateTime? _minDate = new DateTime(2020, 1, 1);

        [ObservableProperty]
        private DateTime? _maxDate = DateTime.Now;

        [ObservableProperty]
        private ObservableCollection<ServiceOrderItens> itemsSummary = new();

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("ServiceOrderItensCollection", out var data)
                && data is ObservableCollection<ServiceOrderItens> originalList)
            {
                ItemsSummary = originalList;
            }
        }

        [RelayCommand]
        void ClearDate() => SelectedDate = null;

        public SummaryViewModel(IServiceOrderService serviceOrderService, IServiceOrderItemsService serviceOrderItemsService, IPaymentOptionsService paymentOptionsService)
        {
            _serviceOrderService = serviceOrderService;
            _serviceOrderItemsService = serviceOrderItemsService;
            _paymentOptionService = paymentOptionsService;

            AvailablePayments.Clear();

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
                TotalPriceToPay += item.Value;
            }
        }

        [RelayCommand]
        private async Task GoBackToCreateServiceOrder()
        {
            var _serviceOrderItens = ServiceOrder.ServiceOrderItens.ToObservableCollection();
            var serviceOrderItems = new Dictionary<string, object>
            {
                { "ServiceOrderItensCollection", _serviceOrderItens },
            };

            await Shell.Current.GoToAsync("///createServiceOrderView", parameters: serviceOrderItems, animate: true);
        }

        [RelayCommand]
        private async Task SaveServiceOrderAndGeneratePDF()
        {
            bool allowed = true;

            try
            {
                DiscountPrice = _calculateDiscount(ServiceOrder.TotalPrice, PaymentMethods);

                if (DiscountPrice > 0)
                    allowed = await Shell.Current.DisplayAlertAsync("Confirmar Desconto?", $"Confirmar Desconto no valor de: R$ {DiscountPrice}?", "Sim", "Não");

                if (allowed)
                {
                    foreach (var item in PaymentMethods)
                    {
                        PaymentOption paymentMethod = new PaymentOption()
                        {
                            Description = item.SelectedPaymentItem.Description,
                            Value = item.Value
                        };

                        ServiceOrder.PaymentOptions.Add(paymentMethod);
                    }

                    ServiceOrder.DiscountPrice = DiscountPrice;
                    ServiceOrder.EmissionDate = (SelectedDate is null ? DateTime.Now : SelectedDate.Value);

                    var loggedUser = await JWToken.GetLoggedUserDataAsync();

                    ServiceOrder.Username = loggedUser.Name;
                    ServiceOrder.UserTelefon = loggedUser.Telefon;

                    await _ceateServiceOrderAsync(ServiceOrder);

                    await GenerateServiceOrderPdf.GenerateServiceOrderAsync(ServiceOrder);

                    await Shell.Current.GoToAsync("///serviceOrderView", animate: true);
                }
            }
            catch
            {
                await Shell.Current.DisplayAlertAsync("Erro", "Por favor selecione ao menos 1 Forma de Pagamento", "Fechar");
            }
        }

        private double _calculateDiscount(double totalPriceToPay, ObservableCollection<PaymentMethodItem> paymentItems)
        {
            double discount = 0;

            foreach (var item in paymentItems)
            {
                discount = (totalPriceToPay -= item.Value);
            }
            
            return discount;
        }

        private async Task _ceateServiceOrderAsync(ServiceOrder serviceOrder)
        {
            try
            {
                await _serviceOrderService.InitializeAsync();
                await _serviceOrderItemsService.InitializeAsync();
                await _paymentOptionService.InitializeAsync();

                await _serviceOrderService.CreateServiceOrderAsync(serviceOrder);

                foreach (var item in serviceOrder.ServiceOrderItens)
                {
                    item.ServiceOrderId = serviceOrder.Id;
                    await _serviceOrderItemsService.CreateServiceOrderItemsAsync(item);
                }
                foreach (var item in serviceOrder.PaymentOptions)
                {
                    item.ServiceOrderId = serviceOrder.Id;
                    await _paymentOptionService.CreatePaymentOptionAsync(item);                                    
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        internal void RemoveItemFromServiceOrderItemCollection(ServiceOrderItens elementToBeRemoved)
        {
            ItemsSummary.Remove(elementToBeRemoved);
        }
    }
}
