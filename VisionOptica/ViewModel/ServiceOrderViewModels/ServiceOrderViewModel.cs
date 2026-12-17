using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.PdfGenerater;
using VisionOptica.Security;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.DoctorServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.Services.LensServices;
using VisionOptica.Services.PaymentOptionsServices;
using VisionOptica.Services.ServiceOrderItemsServices;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel.ServiceOrderViewModels
{
    [QueryProperty(nameof(ServiceOrderItensCollection), "ServiceOrderItensCollection")]
    public partial class ServiceOrderViewModel : ObservableObject, INotifyPropertyChanged
    {
        #region Properties
        private readonly IServiceOrderService _serviceOrderService;
        private readonly IServiceOrderItemsService _serviceOrderItemService;
        private readonly IClientService _clientService;
        private readonly IDoctorService _doctorService;
        private readonly IFrameService _frameService;
        private readonly ILensService _lensService;
        private readonly IPaymentOptionsService _paymentOptionsService;

        public ObservableCollection<MonthOption> MonthOptions { get; set; } = new();
        public ObservableCollection<Client> ClientsList { get; set; } = new();
        public ObservableCollection<Doctor> DoctorsList { get; set; } = new();
        public ObservableCollection<VisionOptica.Model.Frame> FramesList { get; set; } = new();
        public ObservableCollection<Lens> LensesList { get; set; } = new();
        public ObservableCollection<ServiceOrder> ServiceOrderList { get; set; } = new();

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ButtonText))]
        private ObservableCollection<ServiceOrderItens> serviceOrderItensCollection = new();

        [ObservableProperty]
        private int _orderNumber = 0;
        private ServiceOrder _serviceOrderObject { get; set; }
        private Client _selectedClient;
        private Doctor _selectedDoctor { get; set; }
        private VisionOptica.Model.Frame _selectedFrame { get; set; }
        private Lens _selectedLens { get; set; }
        
        public ObservableCollection<string> Years { get; set; } = new ObservableCollection<string> { "Todos" };

        #region SelectedProperties
        public Client SelectedClient
        {
            get => _selectedClient;
            set { _selectedClient = value; OnPropertyChanged(); }
        }

        public Doctor SelectedDoctor
        {
            get => _selectedDoctor;
            set { _selectedDoctor = value; OnPropertyChanged(); }
        }

        public VisionOptica.Model.Frame SelectedFrame
        {
            get => _selectedFrame;
            set { _selectedFrame = value; OnPropertyChanged(); }
        }

        public Lens SelectedLens
        {
            get => _selectedLens;
            set { _selectedLens = value; OnPropertyChanged(); }
        }

        private double _framePrice = 0;

        public double FramePrice
        {
            get => _framePrice;
            set
            {
                if (_framePrice != value)
                {
                    _framePrice = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _lensPrice = 0;

        public double LensPrice
        {
            get => _lensPrice;
            set
            {
                if (_lensPrice != value)
                {
                    _lensPrice = value;
                    OnPropertyChanged();
                }
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ButtonText => $"Adicionar {(ServiceOrderItensCollection.Count.Equals(0) ? "" : $"[{ServiceOrderItensCollection.Count}]")}";

        [ObservableProperty]
        private bool _buttonIsEnabled = false;

        public Action NotifyViewAction { get; set; }

        public ServiceOrder? SelectedServiceOrder { get; internal set; }
        #endregion

        #region Observable and Object Properties
        [ObservableProperty]
        private string _clientName;
        [ObservableProperty]
        private string _clientTelefone;
        [ObservableProperty]
        private string _clientAddress;
        [ObservableProperty]
        private string _doctorName;
        [ObservableProperty]
        private string _frameName;
        [ObservableProperty]
        private string _lensName;
        [ObservableProperty]
        private string _observation;
        [ObservableProperty]
        private double _farLeftEyeSphere;
        [ObservableProperty]
        private double _farLeftEyeCylinder;
        [ObservableProperty]
        private double _farLeftEyeAxis;
        [ObservableProperty]
        private double _farLeftEyeNonPapilarDistance;
        [ObservableProperty]
        private double _farLeftEyeHeight;
        [ObservableProperty]
        private string _farLeftEyeNotes;
        [ObservableProperty]
        private double _nearLeftEyeSphere;
        [ObservableProperty]
        private double _nearLeftEyeCylinder;
        [ObservableProperty]
        private double _nearLeftEyeAxis;
        [ObservableProperty]
        private double _nearLeftEyeNonPapilarDistance;
        [ObservableProperty]
        private double _nearLeftEyeHeight;
        [ObservableProperty]
        private string _nearLeftEyeNotes;
        [ObservableProperty]
        private double _farRightEyeSphere;
        [ObservableProperty]
        private double _farRightEyeCylinder;
        [ObservableProperty]
        private double _farRightEyeAxis;
        [ObservableProperty]
        private double _farRightEyeNonPapilarDistance;
        [ObservableProperty]
        private double _farRightEyeHeight;
        [ObservableProperty]
        private string _farRightEyeNotes;
        [ObservableProperty]
        private double _nearRightEyeSphere;
        [ObservableProperty]
        private double _nearRightEyeCylinder;
        [ObservableProperty]
        private double _nearRightEyeAxis;
        [ObservableProperty]
        private double _nearRightEyeNonPapilarDistance;
        [ObservableProperty]
        private double _nearRightEyeHeight;
        [ObservableProperty]
        private string _nearRightEyeNotes;
        #endregion

        public ServiceOrderViewModel(IServiceOrderService serviceOrderService, IServiceOrderItemsService serviceOrderItemsService, IClientService clientService,
                                IDoctorService doctorService, IFrameService frameService, ILensService lensService,
                                IPaymentOptionsService paymentOptionsService)
        {
            _serviceOrderService = serviceOrderService;
            _serviceOrderItemService = serviceOrderItemsService;
            _clientService = clientService;
            _doctorService = doctorService;
            _frameService = frameService;
            _lensService = lensService;
            _paymentOptionsService = paymentOptionsService;

            ServiceOrderItensCollection.CollectionChanged += OnCollectionChanged;

            MonthOptions = EnumExtensions.GetMonthOptions();
        }

        private async Task GetClientsAsync()
        {
            ClientsList.Clear();

            try
            {
                await _clientService.InitializeAsync();
                var clients = await _clientService.GetClientsAsync();

                if (clients.Any())
                {
                    foreach (var client in clients)
                    {
                        ClientsList.Add(client);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task GetDoctorsAsync()
        {
            DoctorsList.Clear();

            try
            {
                await _doctorService.InitializeAsync();
                var doctors = await _doctorService.GetDoctorsAsync();

                if (doctors.Any())
                {
                    foreach (var doctor in doctors)
                    {
                        DoctorsList.Add(doctor);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task GetFramesAsync()
        {
            FramesList.Clear();

            try
            {
                await _frameService.InitializeAsync();
                var frames = await _frameService.GetFramesAsync();

                if (frames.Any())
                {
                    foreach (var frame in frames)
                    {
                        frame.PriceNewCurrent = ExtensionMethods.TransformNumbersCulture(frame.Price);
                        FramesList.Add(frame);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task GetLensAsync()
        {
            LensesList.Clear();

            try
            {
                await _lensService.InitializeAsync();
                var lenses = await _lensService.GetLenssAsync();

                if (lenses.Any())
                {
                    foreach (var lens in lenses)
                    {
                        lens.PriceNewCurrent = ExtensionMethods.TransformNumbersCulture(lens.Price);
                        LensesList.Add(lens);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        partial void OnServiceOrderItensCollectionChanging(
                                                        ObservableCollection<ServiceOrderItens>? oldValue,
                                                        ObservableCollection<ServiceOrderItens> newValue)
        {
            if (oldValue != null)
                oldValue.CollectionChanged -= OnCollectionChanged;

            if (newValue != null)
                newValue.CollectionChanged += OnCollectionChanged;
        }

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(ButtonText));
        }

        #region All Commands

        [RelayCommand]
        private async Task GetServiceOrdersAndClients()
        {
            ServiceOrderList.Clear();

            try
            {
                await GetClientsAsync();
                await _serviceOrderService.InitializeAsync();
                await _serviceOrderItemService.InitializeAsync();
                await _paymentOptionsService.InitializeAsync();

                var serviceOrders = await _serviceOrderService.GetServiceOrdersAsync();
                var serviceOrderItems = await _serviceOrderItemService.GetServiceOrderItemsAsync();
                var paymentOptions = await _paymentOptionsService.GetPaymentOptionsAsync();

                serviceOrders = await _lookupServiceItemsAsync(serviceOrders, serviceOrderItems);
                serviceOrders = await _lookupPaymentOptionsAsync(serviceOrders, paymentOptions);

                if (serviceOrders.Any())
                {
                    var reorderedList = serviceOrders.OrderByDescending(o => o.EmissionDate);

                    var years = serviceOrders.Select(s => s.EmissionDate.Year).Distinct().ToObservableCollection();

                    foreach (var year in years)
                    {
                        Years.Add(year.ToString());
                    }

                    foreach (var serviceOrder in reorderedList)
                    {
                        serviceOrder.ReducedClientName = ExtensionMethods.ReduceFullNameToOnlyTwoWords(serviceOrder.ClientName);
                        serviceOrder.ReducedDoctorName = ExtensionMethods.ReduceFullNameToOnlyTwoWords(serviceOrder.DoctorName);
                        serviceOrder.EmissionDateString = serviceOrder.EmissionDate.ToShortDateString();

                        ServiceOrderList.Add(serviceOrder);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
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

        private async Task<IEnumerable<ServiceOrder>> _lookupServiceItemsAsync(IEnumerable<ServiceOrder> serviceOrders, IEnumerable<ServiceOrderItens> serviceOrderItems)
        {
            var itemsLookup = serviceOrderItems.ToLookup(item => item.ServiceOrderId);
            foreach (var order in serviceOrders)
            {
                order.ServiceOrderItens = itemsLookup[order.Id].ToList();
            }

            return serviceOrders;
        }

        [RelayCommand]
        private async Task AddServiceOrder()
        {
            if (_selectedClient is not null && _selectedDoctor is not null && (_selectedLens is not null || _selectedFrame is not null))
            {
                ServiceOrder serviceOrder = new();

                ServiceOrderItens serviceOrderItens = new()
                {
                    FrameName = _selectedFrame?.Name,
                    FramePrice = _selectedFrame?.Price,
                    LensName = _selectedLens?.Name,
                    LensPrice = _selectedLens?.Price,
                    EstimatedDeliveryDays = _selectedLens?.EstimatedDeliveryDays,

                    NearLeftEyeSphere = NearLeftEyeSphere,
                    NearLeftEyeCylinder = NearLeftEyeCylinder,
                    NearLeftEyeAxis = NearLeftEyeAxis,
                    NearLeftEyeNonPapilarDistance = NearLeftEyeNonPapilarDistance,
                    NearLeftEyeHeight = NearLeftEyeHeight,
                    NearLeftEyeNotes = NearLeftEyeNotes,

                    FarLeftEyeSphere = FarLeftEyeSphere,
                    FarLeftEyeCylinder = FarLeftEyeCylinder,
                    FarLeftEyeAxis = FarLeftEyeAxis,
                    FarLeftEyeNonPapilarDistance = FarLeftEyeNonPapilarDistance,
                    FarLeftEyeHeight = FarLeftEyeHeight,
                    FarLeftEyeNotes = FarLeftEyeNotes,

                    NearRightEyeSphere = NearRightEyeSphere,
                    NearRightEyeCylinder = NearRightEyeCylinder,
                    NearRightEyeAxis = NearRightEyeAxis,
                    NearRightEyeNonPapilarDistance = NearLeftEyeNonPapilarDistance,
                    NearRightEyeHeight = NearRightEyeHeight,
                    NearRightEyeNotes = NearRightEyeNotes,

                    FarRightEyeSphere = FarRightEyeSphere,
                    FarRightEyeCylinder = FarRightEyeCylinder,
                    FarRightEyeAxis = FarRightEyeAxis,
                    FarRightEyeNonPapilarDistance = FarLeftEyeNonPapilarDistance,
                    FarRightEyeHeight = FarRightEyeHeight,
                    FarRightEyeNotes = FarRightEyeNotes
                };

                serviceOrder.EmissionDate = DateTime.Now;

                double framePrice = serviceOrderItens.FramePrice is null ? 0 : (double)serviceOrderItens.FramePrice;
                double lensePrice = serviceOrderItens.LensPrice is null ? 0 : (double)serviceOrderItens.LensPrice;

                serviceOrder.TotalPrice += (framePrice + lensePrice);
                ServiceOrderItensCollection.Add(serviceOrderItens);

                serviceOrder.ServiceOrderItens = ServiceOrderItensCollection.ToList();
                _serviceOrderObject = serviceOrder;

                if (OrderNumber is 0)
                {
                    await _serviceOrderService.InitializeAsync();
                    serviceOrder.OrderNumber = await _serviceOrderService.GenerateAndVerifyIfServiceOrderNumberExistsAsync(OrderNumber);
                }

                NotifyViewAction?.Invoke();

                ButtonIsEnabled = true;

                GoToSummaryCommand.NotifyCanExecuteChanged();
            }
            else
                await Shell.Current.DisplayAlertAsync("Erro", "Campos Obrigatórios não preenchidos", "Fechar");
        }

        [RelayCommand]
        private async Task VizualiseServiceOrder(ServiceOrder serviceOrder)
        {
            await GenerateServiceOrderPdf.GenerateServiceOrderAsync(serviceOrder);
        }

        [RelayCommand(CanExecute = nameof(CanEnableButton))]
        private async Task GoToSummary()
        {
            _serviceOrderObject.ClientName = SelectedClient.Name;
            _serviceOrderObject.ClientTelefone = SelectedClient.Telefon;
            _serviceOrderObject.ClientAddress = SelectedClient.Adress;
            _serviceOrderObject.DoctorName = SelectedDoctor.Name;
            _serviceOrderObject.Observation = Observation;
            _serviceOrderObject.Username = await JWToken.GetUserNameAsync();

            var serviceOrderSummary = new Dictionary<string, object>
            {
                { "ServiceOrderSummary", _serviceOrderObject },
                { "ServiceOrderItensCollection", ServiceOrderItensCollection }
            };

            await Shell.Current.GoToAsync("summaryView", parameters: serviceOrderSummary, animate: true);
        }
        private bool CanEnableButton() => ButtonIsEnabled;

        [RelayCommand]
        private async Task GetClientsDoctorsFramesAndLenses()
        {
            await GetClientsAsync();
            await GetDoctorsAsync();
            await GetFramesAsync();
            await GetLensAsync();
        }

        [RelayCommand]
        private async Task LogicallyDeleteServiceOrder(ServiceOrder serviceOrder)
        {
            try
            {
                bool allowed = await Shell.Current.DisplayAlertAsync("Excluir O.S.", "Certeja dessja excluir esta O.S.?", "Sim", "Não");

                if (allowed)
                {
                    await _serviceOrderService.InitializeAsync();

                    serviceOrder.IsExcluded = true;
                    await _serviceOrderService.LogicallyDeleteServiceOrderCommand(serviceOrder);

                    await GetServiceOrdersAndClients();
                }
            }
            catch
            {
                await Shell.Current.DisplayAlertAsync("ERRO", "Erro inesperado. Tente novamente. Caso o erro persista, entre em contato com o Desenvolvedor", "Fechar");
            }
        }
        #endregion
    }
}
