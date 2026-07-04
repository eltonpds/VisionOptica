using Microsoft.Extensions.DependencyInjection;
using VisionOptica.Repository;

namespace VisionOptica
{
    public partial class App : Application
    {
        public static UserRepository UserRepo { get; private set; }

        public App(UserRepository userRepo)
        {
            InitializeComponent();

            UserAppTheme = AppTheme.Light;

            UserRepo = userRepo;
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