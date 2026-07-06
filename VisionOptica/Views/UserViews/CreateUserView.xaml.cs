using CommunityToolkit.Maui;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using VisionOptica.Model.Enums;
using VisionOptica.Services;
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
        await Shell.Current.GoToAsync("..", true);
    }

    private void ShowHidePassword_CheckedChanged(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }
}