using CommunityToolkit.Maui.Core.Extensions;
using VisionOptica.Model;
using VisionOptica.Services.ClientServices;
using VisionOptica.Services.ServiceOrderServices;
using VisionOptica.ViewModel.ServiceOrderViewModels;

namespace VisionOptica.Views.ServiceOrderViews;

public partial class ServiceOrderView : ContentPage
{
	private readonly IServiceOrderService _serviceOrderService;
    private readonly IClientService _clientService;

    private MonthOption _selectedMonth;

    public MonthOption SelectedMonth
    {
        get => _selectedMonth;
        set
        {
            if (_selectedMonth != value)
            {
                _selectedMonth = value;
                OnPropertyChanged();
            }
        }
    }

    private int _selectedYear;

    public int SelectedYear
    {
        get => _selectedYear;
        set
        {
            if (_selectedYear != value)
            {
                _selectedYear = value;
                OnPropertyChanged();
            }
        }
    }

    public ServiceOrderView(ServiceOrderViewModel serviceOrderViewModel, IServiceOrderService serviceOrderService, IClientService clientService)
	{
		InitializeComponent();

		BindingContext = serviceOrderViewModel;
		_serviceOrderService = serviceOrderService;
        _clientService = clientService;

        YearList.SelectedIndex = 0;
        MonthList.SelectedIndex = 0;
    }

    #region Client Filter
    private async void OnSearchBarTextClientChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var clients = await _clientService.GetClientByNameAsync(filteredText);
        ClientsList.ItemsSource = clients;

        if (clients.Count() == 0 || string.IsNullOrEmpty(filteredText))
            ClientsList.IsVisible = false;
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
            clientList.Add(client);

        if (clientList.Any() && clientList.FirstOrDefault().Name is string selectedClient)
        {
            FilterSearchBarClient.Text = selectedClient;
            ClientsList.IsVisible = false;
            DropdownBorderClient.IsVisible = false;

            if (BindingContext is ServiceOrderViewModel viewModel)
                viewModel.SelectedClient = clientList.FirstOrDefault();

            ((CollectionView)sender).SelectedItem = null;
        }
    }
    #endregion

    private void OnSelectedMonthChanged(object sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is MonthOption selectedMonth)
            if (BindingContext is ServiceOrderViewModel viewModel)
                if (selectedMonth is null || selectedMonth.Value is 0)
                    ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList;
                else
                    ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList
                                                                    .Where(x => x.EmissionDate.Month.Equals(selectedMonth.Value))
                                                                        .OrderByDescending(o => o.EmissionDate)
                                                                            .ToObservableCollection();
    }

    private void OnSelectedYearChanged(object? sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is string selectedYear)
        {
            if (BindingContext is ServiceOrderViewModel viewModel)
                if (selectedYear is "Todos" && viewModel.ServiceOrderList.Count() is not 0)
                    ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList;
                else if (int.TryParse(selectedYear, out int year) && viewModel.ServiceOrderList.Count() is not 0)
                    ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList
                                                                    .Where(x => x.EmissionDate.Year.Equals(year))
                                                                        .OrderByDescending(x => x.EmissionDate)
                                                                            .ToObservableCollection();
        }        
    }

    private async void NewServiceOrderButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createServiceOrderView", animate: true);
    }

    private async void OnGoBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}