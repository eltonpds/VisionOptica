using VisionOptica.Services.LoginServices;
using VisionOptica.ViewModel;
using VisionOptica.Views;

namespace VisionOptica
{
    public partial class App : Application
    {
        private readonly ILoginService _loginService;
        private readonly TimeSpan _limitedTimeInactivity = TimeSpan.FromMinutes(5);
        private const string KeyPauseDate = "LastPauseUTC";

        public App(ILoginService loginService)
        {
            InitializeComponent();

            _loginService = loginService;

            UserAppTheme = AppTheme.Light;
        }
        protected override void OnStart()
        {
            base.OnStart();
            _verifyInactiveTime();
            var user = _loginService.GetUserSessionAsync();

            if (user.Result is not null)
                Shell.Current.GoToAsync("///home", animate: true);
            else 
                Shell.Current.GoToAsync("login", animate: true);
        }

        protected override void OnSleep()
        {
            base.OnSleep();

            Preferences.Default.Set(KeyPauseDate, DateTime.UtcNow.Ticks);
        }

        protected override void OnResume()
        {
            base.OnResume();
            _verifyInactiveTime();
        }

        private void _verifyInactiveTime()
        {
            if (Preferences.Default.ContainsKey(KeyPauseDate))
            {
                long ticksSalvos = Preferences.Default.Get(KeyPauseDate, 0L);

                Preferences.Default.Remove(KeyPauseDate);

                if (ticksSalvos > 0)
                {
                    DateTime pauseDate = new DateTime(ticksSalvos, DateTimeKind.Utc);
                    TimeSpan pausedTime = DateTime.UtcNow - pauseDate;

                    if (pausedTime > _limitedTimeInactivity)
                    {
                        _loginService.LogoutAsync();
                    }
                }
            }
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

            window.Destroying += (s, e) =>
            {
                if (_loginService.GetUserSessionAsync() is not null)
                    _loginService.LogoutAsync();
            };

            return window;
        }
    }
}