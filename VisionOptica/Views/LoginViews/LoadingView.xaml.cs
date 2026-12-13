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

    protected override async void OnNavigatedTo(NavigatedToEventArgs args)
    {
        if (await isAuthenticated())
        {
            await Shell.Current.GoToAsync("///home", animate: true);
        }
        else
        {
            await Shell.Current.GoToAsync("login", animate: true);
        }
        base.OnNavigatedTo(args);
    }

    async Task<bool> isAuthenticated()
    {
        await Task.Delay(2000);
        User user = await _loginService.GetUserSessionAsync();

        if (user is not null)
            return true;
        else
            return false;

    }

}