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

            window.Width = 800;
            window.Height = 600;
            window.X = (displayInfo.Width / displayInfo.Density - window.Width) / 2;
            window.Y = (displayInfo.Height / displayInfo.Density - window.Height) / 2;

            return window;
        }
    }
}