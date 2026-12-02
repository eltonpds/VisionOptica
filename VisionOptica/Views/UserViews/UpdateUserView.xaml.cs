using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;

namespace VisionOptica.Views.UserViews;

public partial class UpdateUserView : ContentPage
{
    private readonly IUserService _userService;

    public UpdateUserView(UpdateUserViewModel updateUserViewModel, IUserService userService)
	{
        BindingContext = updateUserViewModel;
		InitializeComponent();

        _userService = userService;
    }

    private async void GoBack_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }

    private void ShowHidePassword_CheckedChanged(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }
}