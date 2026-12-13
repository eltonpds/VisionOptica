using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;

namespace VisionOptica.Views.LoginViews;

public partial class LoginView : ContentPage
{
    private readonly ILoginService _loginService;
    private readonly IUserService _userService;

    public LoginView(LoginViewModel loginViewModel, IUserService userService, ILoginService loginService)
    {
        BindingContext = loginViewModel;

        InitializeComponent();

        _userService = userService;
        _loginService = loginService;
    }

    private void ShowHidePassword_CheckedChanged(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }
}