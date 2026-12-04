using VisionOptica.Services.ClientServices;
using VisionOptica.ViewModel.ClientViewModels;

namespace VisionOptica.Views.ClientViews;

public partial class UpdateClientView : ContentPage
{
    private readonly IClientService _clientService;

    public UpdateClientView(UpdateClientViewModel updateClientViewModel, IClientService clientService)
    {
        BindingContext = updateClientViewModel;

        InitializeComponent();

        _clientService = clientService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}