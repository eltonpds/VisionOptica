using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.DoctorServices;
using VisionOptica.Services.FrameServices;
using VisionOptica.Services.LensServices;
using VisionOptica.Services.ServiceOrderServices;
using VisionOptica.ViewModel.ServiceOrderViewModels;

namespace VisionOptica.Views.ServiceOrderViews;

public partial class ServiceOrderView : ContentPage
{
	private readonly IServiceOrderService _serviceOrderService;
    private readonly IClientService _clientService;
    private readonly IDoctorService _doctorService;
    private readonly IFrameService _frameService;
    private readonly ILensService _lensService;

    public ServiceOrderViewModel ViewModel => BindingContext as ServiceOrderViewModel;

    private ObservableCollection<ServiceOrderList> _serviceOrderLists;

    private VisionOptica.Model.Frame _selectedFrame;

    public VisionOptica.Model.Frame SelectedFrame
    {
        get => _selectedFrame;
        set
        {
            if (_selectedFrame != value)
            {
                _selectedFrame = value;
                OnPropertyChanged();
            }
        }
    }

    private Lens _selectedLens;

    public Lens SelectedLens
    {
        get => _selectedLens;
        set
        {
            if (_selectedLens != value)
            {
                _selectedLens = value;
                OnPropertyChanged();
            }
        }
    }

    public ServiceOrderView(ServiceOrderViewModel serviceOrderViewModel, IServiceOrderService serviceOrderService, IClientService clientService,
                                IDoctorService doctorService, IFrameService frameService, ILensService lensService)
	{
		InitializeComponent();
        TurnAllDropdwonInvisible();

        BindingContext = serviceOrderViewModel;
        serviceOrderViewModel.NotifyViewAction = ShowAddedItemDisplay;
        _serviceOrderService = serviceOrderService;
        _clientService = clientService;
        _doctorService = doctorService;
    }

    private void TurnAllDropdwonInvisible()
    {
        DropdownBorderClient.IsVisible = false;
        DropdownBorderDoctor.IsVisible = false;
    }

    #region Client dropdown
    private async void OnSearchBarTextClientChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var clients = await _clientService.GetClientByNameAsync(filteredText);
        ClientsList.ItemsSource = clients;

        if (clients.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            ClientsList.IsVisible = false;
        }
        else
        {
            var result = clients
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ClientsList.ItemsSource = result;
            ClientsList.IsVisible = result.Any();
            DropdownBorderClient.IsVisible = result.Any();
        }
    }

    private void OnSelectionClientChanged(object sender, SelectionChangedEventArgs e)
    {
        Client client = (Client)e.CurrentSelection.FirstOrDefault();
        List<Client> clientList = new List<Client>();

        if (client is not null)
        {
            clientList.Add(client);
        }


        if (clientList.Any() && clientList.FirstOrDefault().Name is string selectedClient)
        {
            FilterSearchBarClient.Text = selectedClient;
            ClientTelefonEntry.Text = clientList.Where(x => x.Name.Equals(selectedClient)).First().Telefon;
            ClientsList.IsVisible = false;
            DropdownBorderClient.IsVisible = false;
        }

        ((CollectionView)sender).SelectedItem = null;
    }
    #endregion

    #region Doctor dropdown
    private async void OnSearchBarTextDoctorChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var doctors = await _doctorService.GetDoctorByNameAsync(filteredText);
        DoctorsList.ItemsSource = doctors;

        if (doctors.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            DoctorsList.IsVisible = false;
        }
        else
        {
            var result = doctors
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            DoctorsList.ItemsSource = result;
            DoctorsList.IsVisible = result.Any();
            DropdownBorderDoctor.IsVisible = result.Any();
        }
    }

    private void OnSelectionDoctorChanged(object sender, SelectionChangedEventArgs e)
    {
        Doctor client = (Doctor)e.CurrentSelection.FirstOrDefault();
        List<Doctor> clientList = new List<Doctor>();

        if (client is not null)
        {
            clientList.Add(client);
        }


        if (clientList.Any() && clientList.FirstOrDefault().Name is string selectedDoctor)
        {
            FilterSearchBarDoctor.Text = selectedDoctor;
            DoctorsList.IsVisible = false;
            DropdownBorderDoctor.IsVisible = false;
        }

        ((CollectionView)sender).SelectedItem = null;
    }
    #endregion

    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        if (BindingContext is ServiceOrderViewModel viewModel)
        { 
            var serviceOrderLists = viewModel.ServiceOrdersList;

            if (serviceOrderLists.Count > 0)
            {
                bool isConfirmed = await DisplayAlertAsync("Contem itens na lista, ao sair a lista será zerada", "Certeza deseja sair?", "Sim", "Não");

                if (isConfirmed)
                {
                    serviceOrderLists.Clear();
                    viewModel.ButtonIsEnabled = false;
                    await Shell.Current.GoToAsync("..", animate: true);
                }
            }
            else
            {
                await Shell.Current.GoToAsync("..", animate: true);
            }
        }
    }

    private void OnSelectedFrameChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        int selectedIndex = picker.SelectedIndex;

        if (selectedIndex is not -1)
        {
            VisionOptica.Model.Frame frame = picker.ItemsSource[selectedIndex] as VisionOptica.Model.Frame;
            FramePrice.Text = frame.PriceNewCurrent;
        }
        else
            FramePrice.Text = string.Empty;
    }

    private void OnSelectedLensChanged(object sender, EventArgs e)
    {
        var picker = (Picker)sender;
        int selectedIndex = picker.SelectedIndex;

        if (selectedIndex is not -1)
        {
            Lens lens = picker.ItemsSource[selectedIndex] as Lens;
            LensPrice.Text = lens.PriceNewCurrent;
        }
        else 
            LensPrice.Text = string.Empty;
    }

    private void ShowAddedItemDisplay()
    {
        DisplayAlertAsync("Item(ns) adicionados", "1 item adicionado à lista", "OK");
    }
}