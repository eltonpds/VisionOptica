using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.Json;
using VisionOptica.Model;
using VisionOptica.Services.LoginServices;

namespace VisionOptica.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ILoginService _loginService;

        
        private User User { get; set; } = new();
 
        [ObservableProperty]
        private string _username;
        [ObservableProperty]
        private string _password;

        public LoginViewModel(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [RelayCommand]
        private async Task Login()
        {
            try
            {
                if (string.IsNullOrEmpty(Username).Equals(false) || string.IsNullOrEmpty(Password).Equals(false))
                {
                    await _loginService.InitializeAsync();
                    var user = await _loginService.LoginAsync(Username, Password);

                    Preferences.Default.Set("loggedUser", JsonSerializer.Serialize(user));
                    Preferences.Default.Set("isLogged", true);
                    await Shell.Current.GoToAsync("///home");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }
    }
}
