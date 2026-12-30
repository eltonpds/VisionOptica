using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using VisionOptica.Model;
using VisionOptica.Services.UserServices;

namespace VisionOptica.ViewModel
{
    [QueryProperty(nameof(User), "UserObject")]
    public partial class UpdateUserViewModel : ObservableObject
    {
        private readonly IUserService _userService;

        [ObservableProperty]
        private User _user;

        public UpdateUserViewModel(IUserService userService)
        {
            this._userService = userService;
        }

        [RelayCommand]
        private async Task UpdateUser()
        {
            if (!string.IsNullOrEmpty(User.Name) && !string.IsNullOrEmpty(User.Username))
            {
                User.Username = User.Username.Trim();

                await _userService.InitializeAsync();

                if (string.IsNullOrEmpty(User.Password))
                {
                    var user = await _userService.GetUserByNameAsync(User.Name);
                    User.Password = user.First().Password;
                } 
                else
                    User.Password = await Security.SecurityServiceProvider.EncryptPassword(User.Password.Trim());

                await _userService.UpdateUserAsync(User);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Erro", "Campo(s) não preenchido(s)", "Fechar");
            }
        }
    }
}
