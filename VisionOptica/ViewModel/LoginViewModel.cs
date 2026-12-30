using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using VisionOptica.Model;
using VisionOptica.Security;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;

namespace VisionOptica.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        protected readonly ILoginService _loginService;
        protected readonly IUserService _userService;

        
        private User User { get; set; } = new();

        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private string _username;
        [ObservableProperty]
        private string _password;

        public record ShowModal(bool IsShowing);

        [ObservableProperty]
        private bool _isModalOpen;

        [RelayCommand]
        private void OpenModal() => IsModalOpen = true;

        [RelayCommand]
        private void CloseModal() => IsModalOpen = false;

        public LoginViewModel()
        {
            WeakReferenceMessenger.Default.Register<ShowModal>(this, (recipient, message) =>
            {
                IsModalOpen = false;
            });
        }

        [ActivatorUtilitiesConstructor]
        public LoginViewModel(ILoginService loginService, IUserService userService): this()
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

                    bool userExists = await _loginService.LoginAsync(Username.Trim(), Password.Trim());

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

        [RelayCommand]
        private async Task GetUserToResetPassword()
        {
            if (!string.IsNullOrEmpty(Name) && !string.IsNullOrEmpty(Username))
            {
                User user = await _userService.GetUserByNameAndUsernameAsync(Name.Trim(), Username.Trim());

                if (user is not null)
                {
                    user.Password = await SecurityServiceProvider.ResetPasswordAsync();

                    await _userService.InitializeAsync();
                    await _userService.UpdateUserAsync(user);
                    await Shell.Current.DisplayAlertAsync("Senha Resetada", "Tente realizar Login novamente", "Fechar");

                    WeakReferenceMessenger.Default.Send(new ShowModal(false));
                }
                else
                    await Shell.Current.DisplayAlertAsync("Erro", "Nenhum usuário encontrado", "Fechar");
            }
        }

        [RelayCommand]
        private async Task OpenRecoverModal() => IsModalOpen = true;
    }
}
