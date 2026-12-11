using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Text.Json;
using VisionOptica.Model;
using VisionOptica.Security;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;
using VisionOptica.Views.UserViews;

namespace VisionOptica.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly ILoginService _loginService;
        private readonly IUserService _userService;

        
        private User User { get; set; } = new();
 
        [ObservableProperty]
        private string _username;
        [ObservableProperty]
        private string _password;

        public LoginViewModel(ILoginService loginService, IUserService userService)
        {
            _loginService = loginService;
            _userService = userService;

            _verifyIfExistsAnyUserToShowCreatUserView();
        }

        [RelayCommand]
        private async Task Login()
        {
            try
            {
                if (string.IsNullOrEmpty(Username).Equals(false) || string.IsNullOrEmpty(Password).Equals(false))
                {
                    await _loginService.InitializeAsync();

                    bool userExists = await _loginService.LoginAsync(Username, Password);

                    if (userExists is false)
                    {
                        await Shell.Current.DisplayAlertAsync("ERRO", "Usuário ou senha errada", "Fechar");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        private async void _verifyIfExistsAnyUserToShowCreatUserView()
        {
            await _userService.InitializeAsync();
            var users = await _userService.GetUsersAsync();

            if (users.Count() is 0)
            {
                await Shell.Current.GoToAsync("createUserView", animate: true, new Dictionary<string, object>
                {
                    { "IsFirstUser", true }
                });
            }
        }
    }
}
