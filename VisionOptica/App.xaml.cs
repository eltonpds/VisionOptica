using VisionOptica.Views;

namespace VisionOptica
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            UserAppTheme = AppTheme.Light;

            bool isLogged = Preferences.Default.Get("isLogged", false);

            if (isLogged)
                Application.Current.OpenWindow(new HomeView().Window);
            else
                Application.Current.OpenWindow(new LoadingView().Window);
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var displayInfo = DeviceDisplay.Current.MainDisplayInfo;

            var window = new Window(new AppShell());

            window.Width = 1366+16;
            window.Height = 688+40;
            window.X = -8;
            window.Y = 0;
            //window.IsMaximizable = true;

            return window;
        }
    }
}