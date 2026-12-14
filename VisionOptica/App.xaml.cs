using VisionOptica.Security;
using VisionOptica.Services.LoginServices;
using VisionOptica.ViewModel;
using VisionOptica.Views;

namespace VisionOptica
{
    public partial class App : Application
    {
        private readonly ILoginService _loginService;

        public App(ILoginService loginService)
        {
            InitializeComponent();

            _loginService = loginService;

            UserAppTheme = AppTheme.Light;
        }
        protected override void OnStart()
        {
            base.OnStart();

            var token = _loginService.GetToken();

            bool isExpired = JWToken.IsTokenExpired();

            if (isExpired)
                Shell.Current.GoToAsync("login", animate: true);
            else
                Shell.Current.GoToAsync("///home", animate: true);
        }

        protected override void OnResume()
        {
            base.OnResume();

            var token = _loginService.GetToken();

            bool isExpired = JWToken.IsTokenExpired();

            if (isExpired)
                Shell.Current.GoToAsync("login", animate: true);
            else
                Shell.Current.GoToAsync("///home", animate: true);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell(_loginService))
            {
                X = -8,
                Y = 0,
                Width = 1920,
                Height = 1080,
                IsMaximizable = true
            };

            return window;
        }
    }
}