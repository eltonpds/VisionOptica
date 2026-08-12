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
            if (!string.IsNullOrEmpty(User.Name))
            {
                await _userService.InitializeAsync();
                await _userService.UpdateUserAsync(_user);

                await Shell.Current.GoToAsync("..", animate: true);
            }
            else
            {
                await Shell.Current.DisplayAlertAsync("Error", "Campo(s) não preenchido(s)", "OK");
            }
        }
    }
}
