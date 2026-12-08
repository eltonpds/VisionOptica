using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.ClientServices;

namespace VisionOptica.ViewModel.ClientViewModels
{
    public partial class ClientViewModel : ObservableObject
    {
        private readonly IClientService _clientService;
        public ObservableCollection<Client> Clients { get; set; } = new();

        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private string _telefon;
        [ObservableProperty]
        private string _adress;

        public ClientViewModel(IClientService clientService)
        {
            this._clientService = clientService;
        }

        [RelayCommand]
        public async Task GetClients()
        {
            Clients.Clear();

            try
            {
                await _clientService.InitializeAsync();
                var clients = await _clientService.GetClientsAsync();

                if (clients.Any())
                {
                    foreach (var client in clients)
                    {
                        Clients.Add(client);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateClient()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    Client client = new()
                    {
                        Name = Name,
                        Telefon = Telefon,
                        Adress = Adress
                    };

                    await _clientService.InitializeAsync();
                    await _clientService.CreateClientAsync(client);
                    await _emptyAllValues();
                    await _clientService.GetClientsAsync();

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Campos não preenchidos", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async Task _emptyAllValues()
        {
            Name = string.Empty;
            Telefon = string.Empty;
        }

        [RelayCommand]
        private async Task UpdateClient(Client client) =>
       await Shell.Current.GoToAsync("updateClientView", animate: true, new Dictionary<string, object>
        {
            {"ClientObject", client }
        });

        [RelayCommand]
        private async Task DeleteClient(Client client)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão do usuário : \n\n \"{client.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _clientService.InitializeAsync();
                    await _clientService.DeleteClientAsync(client);
                    await GetClients();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }
    }
}
