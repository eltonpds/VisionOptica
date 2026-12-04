using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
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

        public ObservableCollection<Client> ClientsList { get; set; } = new();
        public ObservableCollection<Doctor> DoctorsList { get; set; } = new();
        public ObservableCollection<VisionOptica.Model.Frame> FramesList { get; set; } = new();
        public ObservableCollection<Lens> LensesList { get; set; } = new();

        public ObservableCollection<ServiceOrderList> ServiceOrdersList { get; set; } = new();

        private Client _selectedClient;
        private Doctor _selectedDoctor { get; set; }
        private VisionOptica.Model.Frame _selectedFrame { get; set; }
        private Lens _selectedLens { get; set; }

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

        public ObservableCollection<ItemPickerEnum> PickerEnumList { get; set; } = new();

        [ObservableProperty]
        private ItemPickerEnum _selectedPickerEnum;

        public string ButtonText => $"Adicionar {( ServiceOrdersList.Count.Equals(0) ? "" : $"[{ServiceOrdersList.Count}]")}";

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
        private double _nearRightEyeSphere;
        [ObservableProperty]
        private double _nearRightEyeCylinder;
        [ObservableProperty]
        private double _nearRightEyeAxis;
        [ObservableProperty]
        private double _nearRightEyeNonPapilarDistance;
        [ObservableProperty]
        private double _nearRightEyeHeight;
        #endregion

        public ServiceOrderViewModel(IServiceOrderService serviceOrderService, IClientService clientService,
                                IDoctorService doctorService, IFrameService frameService, ILensService lensService)
        {
            _serviceOrderService = serviceOrderService;
            _clientService = clientService;
            _doctorService = doctorService;
            _frameService = frameService;
            _lensService = lensService;

            ServiceOrdersList = new ObservableCollection<ServiceOrderList>();

            ServiceOrdersList.CollectionChanged += OnChangingServiceOrderList;
        }

        [RelayCommand]
        private async Task GetServiceOrders()
        {
            ServiceOrdersList.Clear();

            try
            {
                await _serviceOrderService.InitializeAsync();
                var serviceOrders = await _serviceOrderService.GetServiceOrdersAsync();

                if (serviceOrders.Any())
                {
                    foreach (var serviceOrder in serviceOrders)
                    {
                        //ServiceOrdersList.Add(serviceOrder);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async void ClearAllPickers()
        {
            await GetFrames();
            FramePrice = 0;
            await GetLens();
            LensPrice = 0;
        }

        private async Task GetClients()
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

        private async Task GetDoctors()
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

        private async Task GetFrames()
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

        private async Task GetLens()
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

        private void OnChangingServiceOrderList(object sender, NotifyCollectionChangedEventArgs e)
        {
            OnPropertyChanged(nameof(ButtonText));
        }

        #region All Commands
        [RelayCommand]
        private async Task CreateServiceOrder()
        {
            try
            {
                if (!string.IsNullOrEmpty("ClientName"))
                {
                    ServiceOrder serviceOrder = new()
                    {
                        OrderNumber = ExtensionMethods.CreateOrderNumberAcordinglyToDate(),
                        ClientName = ClientName,
                        ClientTelefone = ClientTelefone,
                        DoctorName = DoctorName,

                        Observation = Observation
                    };

                    await _serviceOrderService.InitializeAsync();
                    await _serviceOrderService.CreateServiceOrderAsync(serviceOrder);
                    await _serviceOrderService.GetServiceOrdersAsync();

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Campos obrigatórios em branco", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task UpdateServiceOrder(ServiceOrder serviceOrder) =>
       await Shell.Current.GoToAsync("updateServiceOrderView", animate: true, new Dictionary<string, object>
        {
            {"ServiceOrderObject", serviceOrder }
        });

        [RelayCommand]
        private void AddServiceOrder()
        {
            if (_selectedClient is not null && _selectedDoctor is not null && _selectedFrame is not null && _selectedLens is not null)
            {
                ServiceOrderList serviceOrderList = new()
                {
                    FrameName = _selectedFrame.Name,
                    FramePrice = _selectedFrame.Price,
                    LensName = _selectedLens.Name,
                    LensPrice = _selectedLens.Price,

                    NearLeftEyeSphere = NearLeftEyeSphere,
                    NearLeftEyeCylinder = NearLeftEyeCylinder,
                    NearLeftEyeAxis = NearLeftEyeAxis,
                    NearLeftEyeNonPapilarDistance = NearLeftEyeNonPapilarDistance,
                    NearLeftEyeHeight = NearLeftEyeHeight,

                    FarLeftEyeSphere = FarLeftEyeSphere,
                    FarLeftEyeCylinder = FarLeftEyeCylinder,
                    FarLeftEyeAxis = FarLeftEyeAxis,
                    FarLeftEyeNonPapilarDistance = FarLeftEyeNonPapilarDistance,
                    FarLeftEyeHeight = FarLeftEyeHeight,

                    NearRightEyeSphere = NearRightEyeSphere,
                    NearRightEyeCylinder = NearRightEyeCylinder,
                    NearRightEyeAxis = NearRightEyeAxis,
                    NearRightEyeNonPapilarDistance = NearLeftEyeNonPapilarDistance,
                    NearRightEyeHeight = NearRightEyeHeight,

                    FarRightEyeSphere = FarRightEyeSphere,
                    FarRightEyeCylinder = FarRightEyeCylinder,
                    FarRightEyeAxis = FarRightEyeAxis,
                    FarRightEyeNonPapilarDistance = FarLeftEyeNonPapilarDistance,
                    FarRightEyeHeight = FarRightEyeHeight
                };

                ServiceOrdersList.Add(serviceOrderList);

                NotifyViewAction?.Invoke();

                ButtonIsEnabled = true;

                GoToSummaryCommand.NotifyCanExecuteChanged();

                ClearAllPickers();
            }
            else
                Shell.Current.DisplayAlertAsync("Erro", "Campos Obrigatórios não preenchidos", "Fechar");
        }

        [RelayCommand(CanExecute = nameof(CanEnableButton))]
        private async Task GoToSummary()
        {
            var serviceOrderList = new Dictionary<string, object>
            {
                { "ServiceOrderListSummary", ServiceOrdersList }
            };

            await Shell.Current.GoToAsync("summaryView", parameters: serviceOrderList, animate: true);
        }
        private bool CanEnableButton() => ButtonIsEnabled;

        [RelayCommand]
        private async Task GetClientsDoctorsFramesAndLenses()
        {
            await GetClients();
            await GetDoctors();
            await GetFrames();
            await GetLens();
        }
        #endregion
    }
}
