using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Security;
using VisionOptica.Services.UserServices;
using static VisionOptica.ViewModel.LoginViewModel;

namespace VisionOptica.ViewModel
{
    public partial class UserViewModel: ObservableObject, IQueryAttributable
    {
        private readonly IUserService _userService;
        public ObservableCollection<User> Users { get; set; } = new();

        [ObservableProperty]
        private string _name;
        [ObservableProperty]
        private string _username;
        [ObservableProperty]
        private string _password;
        [ObservableProperty]
        private string _telefon;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotFirstUser))]
        private bool _isFirstUser;

        public bool IsNotFirstUser => !IsFirstUser;

        public UserViewModel(IUserService userService)
        {
            this._userService = userService;
        }

        [RelayCommand]
        public async Task GetUsers()
        {
            Users.Clear();

            try
            {
                await _userService.InitializeAsync();
                var users = await _userService.GetUsersAsync();

                if (users.Any())
                {
                    foreach (var user in users)
                    {
                        user.Password = string.Empty;
                        Users.Add(user);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateUser()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    User user = new()
                    {
                        Name = Name,
                        Username = Username.Trim(),
                        Password = Password.Trim(),
                        Telefon = Telefon
                    };

                    user.Password = await SecurityServiceProvider.EncryptPassword(user.Password);

                    await _userService.InitializeAsync();
                    await _userService.CreateUserAsync(user);

                    if (IsFirstUser)
                    {
                        await Shell.Current.DisplayAlertAsync("Sucesso", "Usuário cadastrado! Faça login para continuar.", "OK");
                        await Shell.Current.GoToAsync("///login", animate: true);
                        return;
                    }

                    await _userService.GetUsersAsync();

                    await Shell.Current.GoToAsync("..", animate: true);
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

        [RelayCommand]
        private async Task UpdateUser(User user) =>
       await Shell.Current.GoToAsync("updateUserView",animate: true, new Dictionary<string, object>
        {
            {"UserObject", user }
        });

        [RelayCommand]
        private async Task DeleteUser(User user)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão do usuário : \n\n \"{user.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    bool isUserToDeleteLogged = await _verifyIfUserToDeleteIsLoggedAsync(user.Username);

                    if (isUserToDeleteLogged)
                        await Shell.Current.DisplayAlertAsync("Erro", "O Usuário que está tentando deletar está logado no momento. Realize login com outro usuário e tente novamente", "Fechar");

                    await _userService.InitializeAsync();
                    await _userService.DeleteUserAsync(user);
                    await GetUsers();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }

        private async Task<bool> _verifyIfUserToDeleteIsLoggedAsync(string username)
        {
            var loggedUsername = await JWToken.GetUserNameAsync();

            if (loggedUsername.Equals(username))
                return true;
            else
                return false;
        }

        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("IsFirstUser", out var value) && value is bool result)
                IsFirstUser = result;
            else
                IsFirstUser = false;
        }
    }
}
