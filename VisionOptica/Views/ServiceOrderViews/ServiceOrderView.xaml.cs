using CommunityToolkit.Maui.Core.Extensions;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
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

    private string _selectedYear;

    public string SelectedYear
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
        {
            SelectedMonth = selectedMonth;

            if (BindingContext is ServiceOrderViewModel viewModel)
                if (viewModel.ServiceOrderList.Count() is not 0 && selectedMonth is not null && selectedMonth.Value is 0 && SelectedYear is "Todos")
                    _returnListWithoutAnyFilter(viewModel);

                else if (viewModel.ServiceOrderList.Count() is not 0 && selectedMonth is not null && selectedMonth.Value is not 0 && SelectedYear is "Todos")
                    _returnListWithMonthFilter(viewModel, selectedMonth.Value);

                else if (viewModel.ServiceOrderList.Count() is not 0 && selectedMonth is not null && selectedMonth.Value is 0 && SelectedYear is not null && SelectedYear is not "Todos")
                    _returnListWithYearFilter(viewModel, int.Parse(SelectedYear));

                else if (viewModel.ServiceOrderList.Count() is not 0 && selectedMonth is not null && selectedMonth.Value is not 0 && SelectedYear is not null && SelectedYear is not "Todos")
                    _returnListWithMonthAndYearFilter(viewModel, selectedMonth.Value, int.Parse(SelectedYear));
        }
    }

    private void OnSelectedYearChanged(object? sender, EventArgs e)
    {
        if (sender is Picker picker && picker.SelectedItem is string selectedYear)
        {
            SelectedYear = selectedYear;
            if (BindingContext is ServiceOrderViewModel viewModel)
            {
                if (selectedYear is "Todos" && SelectedMonth is not null && SelectedMonth.Value is 0 && viewModel.ServiceOrderList.Count() is not 0)
                    _returnListWithoutAnyFilter(viewModel);

                if (selectedYear is "Todos" && SelectedMonth is not null && SelectedMonth.Value is not 0 && viewModel.ServiceOrderList.Count() is not 0)
                    _returnListWithMonthFilter(viewModel, SelectedMonth.Value);

                if (selectedYear is not "Todos" && SelectedMonth is not null && SelectedMonth.Value is 0 && viewModel.ServiceOrderList.Count() is not 0)
                    _returnListWithYearFilter(viewModel, int.Parse(selectedYear));

                if (selectedYear is not "Todos" && SelectedMonth is not null && SelectedMonth.Value is not 0 && viewModel.ServiceOrderList.Count() is not 0)
                    _returnListWithMonthAndYearFilter(viewModel, SelectedMonth.Value, int.Parse(selectedYear));                    
            }
        }
    }

    private void _returnListWithoutAnyFilter(ServiceOrderViewModel viewModel)
    {
        ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList.OrderByDescending(o => o.EmissionDate).ToObservableCollection();
    }

    private void _returnListWithYearFilter(ServiceOrderViewModel viewModel, int year)
    {
        ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList
                                                                        .Where(x => x.EmissionDate.Year.Equals(year))
                                                                            .OrderByDescending(x => x.EmissionDate)
                                                                                .ToObservableCollection();
    }

    private void _returnListWithMonthFilter(ServiceOrderViewModel viewModel, int month)
    {
        ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList
                                                                        .Where(x => x.EmissionDate.Month.Equals(month))
                                                                            .OrderByDescending(o => o.EmissionDate)
                                                                                .ToObservableCollection();
    }

    private void _returnListWithMonthAndYearFilter(ServiceOrderViewModel viewModel, int month, int year)
    {
        ServiceOrderCollectionView.ItemsSource = viewModel.ServiceOrderList
                                                                    .Where(x => x.EmissionDate.Month.Equals(month) && x.EmissionDate.Year.Equals(year))
                                                                        .OrderByDescending(o => o.EmissionDate)
                                                                            .ToObservableCollection();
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