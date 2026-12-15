using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Security;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.DoctorServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.Services.LensServices;
using VisionOptica.Services.ServiceOrderServices;

namespace VisionOptica.ViewModel.ServiceOrderViewModels
{
    public partial class ServiceOrderViewModel : ObservableObject, INotifyPropertyChanged
    {
        private readonly IServiceOrderService _serviceOrderService;
        private readonly IClientService _clientService;
        private readonly IDoctorService _doctorService;
        private readonly IFrameService _frameService;
        private readonly ILensService _lensService;

        public ObservableCollection<MonthOption> MonthOptions { get; set; } = new();
        public ObservableCollection<Client> ClientsList { get; set; } = new();
        public ObservableCollection<Doctor> DoctorsList { get; set; } = new();
        public ObservableCollection<VisionOptica.Model.Frame> FramesList { get; set; } = new();
        public ObservableCollection<Lens> LensesList { get; set; } = new();
        public ObservableCollection<ServiceOrder> ServiceOrderList { get; set; } = new();
        public ObservableCollection<ServiceOrderItens> ServiceOrderItensCollection { get; set; } = new();

        private ServiceOrder _serviceOrderObject { get; set; }
        private Client _selectedClient;
        private Doctor _selectedDoctor { get; set; }
        private VisionOptica.Model.Frame _selectedFrame { get; set; }
        private Lens _selectedLens { get; set; }
        
        public ObservableCollection<string> Years { get; set; } = new ObservableCollection<string> { "Todos" };


        //public ObservableCollection<ServiceOrderDTO> ServiceOrderDTOs { get; set; } = new();

        //public void LoadTable(List<ServiceOrder> orders)
        //{
        //    var lines = orders.SelectMany(os => os.ServiceOrderItens.Select(item => new ServiceOrderDTO
        //    {
        //        OrderNumber = os.OrderNumber,
        //        ClienteName = os.ClientName,
        //        FrameName = item.FrameName,
        //        FramePrice = (item.FramePrice is null ? 0 : (double)item.FramePrice),
        //        LensName = item.LensName,
        //        LensPrice = (item.LensPrice is null ? 0 : (double)item.LensPrice),
        //        TotalPrice = os.TotalPrice,
        //        EmissionDate = os.EmissionDate,
        //        UserName = os.Username
        //    }));

        //    ServiceOrderDTOs = new ObservableCollection<ServiceOrderDTO>(lines);
        //}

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

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public string ButtonText => $"Adicionar {(ServiceOrderItensCollection.Count.Equals(0) ? "" : $"[{ServiceOrderItensCollection.Count}]")}";

        [ObservableProperty]
        private bool _buttonIsEnabled = false;

        public Action NotifyViewAction { get; set; }
        #endregion

        #region Properties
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

        public ServiceOrderViewModel(IServiceOrderService serviceOrderService, IClientService clientService,
                                IDoctorService doctorService, IFrameService frameService, ILensService lensService)
        {
            _serviceOrderService = serviceOrderService;
            _clientService = clientService;
            _doctorService = doctorService;
            _frameService = frameService;
            _lensService = lensService;

            ServiceOrderItensCollection = new ObservableCollection<ServiceOrderItens>();
            ServiceOrderItensCollection.CollectionChanged += OnChangingServiceOrderItens;

            MonthOptions = EnumExtensions.GetMonthOptions();
        }

        [RelayCommand]
        private async Task GetServiceOrdersAndClients()
        {
            ServiceOrderList.Clear();

            try
            {
                await _serviceOrderService.InitializeAsync();
                await GetClientsAsync();
                var serviceOrders = await _serviceOrderService.GetServiceOrdersAsync();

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
                        serviceOrder.DoctorName = ExtensionMethods.ReduceFullNameToOnlyTwoWords(serviceOrder.DoctorName);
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

        private void OnChangingServiceOrderItens(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(ButtonText));
        }

        #region All Commands
        [RelayCommand]
        private async Task UpdateServiceOrder(ServiceOrder serviceOrder) =>
       await Shell.Current.GoToAsync("updateCreateServiceOrderView", animate: true, new Dictionary<string, object>
        {
            {"ServiceOrderObject", serviceOrder }
        });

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
                serviceOrder.ServiceOrderItens.Add(serviceOrderItens);

                _serviceOrderObject = serviceOrder;

                NotifyViewAction?.Invoke();

                ButtonIsEnabled = true;

                GoToSummaryCommand.NotifyCanExecuteChanged();
            }
            else
                await Shell.Current.DisplayAlertAsync("Erro", "Campos Obrigatórios não preenchidos", "Fechar");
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
        #endregion
    }
}
