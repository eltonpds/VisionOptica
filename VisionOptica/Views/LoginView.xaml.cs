using VisionOptica.Services.LoginServices;
using VisionOptica.ViewModel;

namespace VisionOptica.Views;

public partial class LoginView : ContentPage
{
    private readonly ILoginService _loginService;

	public LoginView(ILoginService loginService, LoginViewModel loginViewModel)
    {
        InitializeComponent();

        BindingContext = loginViewModel;
        _loginService = loginService;
    }

    private void ShowHidePassword_CheckedChanged(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
    }
}