using Microsoft.IdentityModel.Tokens;
using VisionOptica.Security;
using VisionOptica.Services.LoginServices;
using VisionOptica.Services.UserServices;
using VisionOptica.ViewModel;
using VisionOptica.Views.LoginViews;

namespace VisionOptica
{
    public partial class App : Application
    {
        private readonly ILoginService _loginService;
        private readonly IUserService _userService;

        public App(ILoginService loginService, IUserService userService)
        {
            InitializeComponent();

            _loginService = loginService;
            _userService = userService;

            UserAppTheme = AppTheme.Light;
        }

        protected override async void OnStart()
        {
            try
            {
                base.OnStart();

                await _onAuthenticatAsync();
            }
            catch
            {
                if (Windows.Count > 0)
                    Windows[0].Page = new NavigationPage(new LoadingView(_loginService));
            }
        }

        protected override async void OnResume()
        {
            base.OnResume();

            await _onAuthenticatAsync();
        }

        private async Task _onAuthenticatAsync()
        {

            var token = await _loginService.GetTokenAsync();

            bool isExpired = await JWToken.IsTokenExpiredAsync();

            if (isExpired)
                await Shell.Current.GoToAsync("///login", animate: true);
            else
                await Shell.Current.GoToAsync("///home", animate: true);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell(_loginService));

#if WINDOWS
            window.HandlerChanged += (s, e) =>
            {
                if (window.Handler?.PlatformView is Microsoft.UI.Xaml.Window nativeWindow)
                    if (nativeWindow.AppWindow.Presenter is Microsoft.UI.Windowing.OverlappedPresenter presenter)
                        presenter.Maximize();
            };
#endif
            return window;
        }
    }
}