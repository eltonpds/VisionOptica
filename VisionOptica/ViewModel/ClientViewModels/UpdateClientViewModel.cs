using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VisionOptica.Model;
using VisionOptica.Services.ClientServices;

namespace VisionOptica.ViewModel.ClientViewModels
{
    [QueryProperty(nameof(Client), "ClientObject")]
    public partial class UpdateClientViewModel : ObservableObject
    {
        private readonly IClientService _clientService;

        [ObservableProperty]
        private Client _client;

        public UpdateClientViewModel(IClientService clientService)
        {
            this._clientService = clientService;
        }

        [RelayCommand]
        private async Task UpdateClient()
        {
            if (!string.IsNullOrEmpty(Client.Name))
            {
                await _clientService.InitializeAsync();
                await _clientService.UpdateClientAsync(_client);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }
    }
}
