using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using VisionOptica.Services;
using VisionOptica.ViewModel;
using VisionOptica.Views.UserViews;

namespace VisionOptica
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder.Services.AddSingleton<UserViewModel>();        
            builder.Services.AddTransient<UpdateUserViewModel>();

            builder.Services.AddTransient<CrudUserView>();
            builder.Services.AddTransient<CreateUserView>();
            builder.Services.AddTransient<UpdateUserView>();

            builder.Services.AddSingleton<IUserService, UserService>();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif
            
            return builder.Build();
        }
    }
}
