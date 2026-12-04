using VisionOptica.Model;
using VisionOptica.Services.ClientServices;
using VisionOptica.ViewModel.ClientViewModels;

namespace VisionOptica.Views.ClientViews;

public partial class ReadClientView : ContentPage
{
	private readonly IClientService _clientService;
	
	public ReadClientView(ClientViewModel clientViewModel, IClientService clientService)
	{
		BindingContext = clientViewModel;

		InitializeComponent();

		_clientService = clientService;
        DropdownBorder.IsVisible = false;
    }

    private async void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        string filteredText = ((SearchBar)sender).Text;
        var clients = await _clientService.GetClientByNameAsync(filteredText);
        ClientsList.ItemsSource = clients;

        if (clients.Count() == 0 || string.IsNullOrEmpty(filteredText))
        {
            ClientsList.IsVisible = false;
            ClientGrid.ItemsSource = clients;
        }
        else
        {
            var result = clients
                .Where(x => x.Name.Contains(((SearchBar)sender).Text, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ClientsList.ItemsSource = result;
            ClientsList.IsVisible = result.Any();
            DropdownBorder.IsVisible = result.Any();
        }
    }

    private void OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        Client client = (Client)e.CurrentSelection.FirstOrDefault();
        List<Client> clientList = new List<Client>();

        if (client is not null)
        {
            clientList.Add(client);
        }


        if (clientList.Any() && clientList.FirstOrDefault().Name is string selectedClient)
        {
            FilterSearchBar.Text = selectedClient;
            ClientsList.IsVisible = false;
            DropdownBorder.IsVisible = false;
            ClientGrid.ItemsSource = clientList;
        }

        ((CollectionView)sender).SelectedItem = null;
    }

    private async void NewClientButton_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("createClientView", true);
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//home", animate: true);
    }
}