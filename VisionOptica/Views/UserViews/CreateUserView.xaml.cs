using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;

namespace VisionOptica.Views.UserViews;

public partial class CreateUserView : ContentPage
{
    private readonly IUserService _userService;

    public CreateUserView(UserViewModel userViewModel, IUserService userService)
	{
		InitializeComponent();

        BindingContext = userViewModel;

        _userService = userService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//crudUserView", true);
    }

    private void ShowHidePassword_CheckedChanged(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }
}