using VisionOptica.Model;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;

namespace VisionOptica.Views.LoginViews;

public partial class LoadingView : ContentPage
{
    private readonly ILoginService _loginService;

    public LoadingView(ILoginService loginService)
    {
        InitializeComponent();
        _loginService = loginService;
    }

}