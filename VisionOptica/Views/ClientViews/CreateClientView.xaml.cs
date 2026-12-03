using VisionOptica.Services.ClientServices;
using VisionOptica.ViewModel.ClientViewModels;

namespace VisionOptica.Views.ClientViews;

public partial class CreateClientView : ContentPage
{
    private readonly IClientService _clientService;

    public CreateClientView(ClientViewModel clientViewModel, IClientService clientService)
    {
        BindingContext = clientViewModel;

        InitializeComponent();

        _clientService = clientService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}