using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Animations;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Services.PaymentOptionsServices;
using VisionOptica.Services.ServiceOrderItemsServices;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel
{
    public partial class ReportViewModel: ObservableObject
    {
        private readonly IServiceOrderService _serviceOrderService;
        private readonly IServiceOrderItemsService _serviceOrderItemService;
        private readonly IPaymentOptionsService _paymentOptionsService;
        public ObservableCollection<MonthOption> MonthOptions { get; set; } = new();
        public ObservableCollection<string> Years { get; set; } = new ObservableCollection<string> { "Todos" };

        [ObservableProperty]
        private MonthOption _selectedMonth;


        [ObservableProperty]
        private string _selectedYear;

        public ReportViewModel(IServiceOrderService serviceOrderService, 
                                    IServiceOrderItemsService serviceOrderItemsService,
                                        IPaymentOptionsService paymentOptionsService)
        {
            _serviceOrderService = serviceOrderService;
            _serviceOrderItemService = serviceOrderItemsService;
            _paymentOptionsService = paymentOptionsService;

            MonthOptions = EnumExtensions.GetMonthOptions();

            _getAvailableYears();
        }

        private async void _getAvailableYears()
        {
            await _serviceOrderService.InitializeAsync();
            IEnumerable<ServiceOrder> serviceOrders = await _serviceOrderService.GetServiceOrdersAsync();
            List<int> years = serviceOrders.Select(s => s.EmissionDate.Year).Distinct().ToList();

            foreach (var item in years)
            {
                Years.Add(item.ToString());
            }
        }

        [RelayCommand]
        private async Task GeneratePDFAccordinglyToFilters()
        {
            await _serviceOrderService.InitializeAsync();
            await _serviceOrderItemService.InitializeAsync();
            await _paymentOptionsService.InitializeAsync();

            var serviceOrders = await _serviceOrderService.GetServiceOrdersAsync();
            var serviceOrderItems = await _serviceOrderItemService.GetServiceOrderItemsAsync();
            var paymentOptions = await _paymentOptionsService.GetPaymentOptionsAsync();

            serviceOrders = await _lookupServiceItemsAsync(serviceOrders, serviceOrderItems);
            serviceOrders = await _lookupPaymentOptionsAsync(serviceOrders, paymentOptions);

            if (SelectedMonth is null && SelectedYear is "Todos")
                await _mountReportObjectAndCreateReport(serviceOrders);

            else if (SelectedMonth is null && SelectedYear is not "Todos")
            {
                int year = int.Parse(SelectedYear);

                var filteredServiceOrderByYear = serviceOrders.Where(w => w.EmissionDate.Year == year).ToList();

                await _mountReportObjectAndCreateReport(filteredServiceOrderByYear, year);
            }
        }

        private async Task _mountReportObjectAndCreateReport(IEnumerable<ServiceOrder> serviceOrders, int year = 0)
        {
            var serviceOrderItens = serviceOrders.SelectMany(s => s.ServiceOrderItens).ToList();
            int manyFramesSelled = serviceOrderItens.Where(w => w.FrameName is not null).ToList().Count();
            int manyLensesSelled = serviceOrderItens.Where(w => w.LensName is not null).ToList().Count();

            double totalDiscountGiven = serviceOrders.Where(w => w.DiscountPrice is not 0.0).Select(s => s.DiscountPrice).Sum();
            double totalPriceSelled = serviceOrders.Select(s => s.TotalPrice).Sum();

            Report report = new Report
            {
                ManyFramesSelled = manyFramesSelled,
                ManyLensesSelled = manyLensesSelled,
                TotalDiscountGiven = totalDiscountGiven,
                TotalValueSelled = totalPriceSelled
            };

            await PdfGenerater.GenerateServiceOrderPdf.GenerateServiceOrderReportWithYearFilterAsync(serviceOrders, report, year);
        }

        private async Task<IEnumerable<ServiceOrder>> _lookupServiceItemsAsync(IEnumerable<ServiceOrder> serviceOrders, IEnumerable<ServiceOrderItens> serviceOrderItems)
        {
            var itemsLookup = serviceOrderItems.ToLookup(item => item.ServiceOrderId);
            foreach (var order in serviceOrders)
            {
                order.ServiceOrderItens = itemsLookup[order.Id].ToList();
            }

            return serviceOrders;
        }

        private async Task<IEnumerable<ServiceOrder>> _lookupPaymentOptionsAsync(IEnumerable<ServiceOrder> serviceOrders, IEnumerable<PaymentOption> paymentOptions)
        {
            var paymentOptionsLookup = paymentOptions.ToLookup(payments => payments.ServiceOrderId);

            foreach (var order in serviceOrders)
            {
                order.PaymentOptions = paymentOptionsLookup[order.Id].ToList();
            }

            return serviceOrders;
        }
    }
}
