using Microsoft.Extensions.Logging;
using AppMoviles.Services;
using AppMoviles.Views;
using AppMoviles.ViewModels;

namespace AppMoviles
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            // ==================== SERVICIOS ====================
            builder.Services.AddSingleton<ApiService>();
            builder.Services.AddSingleton<AuthService>();
            builder.Services.AddSingleton<ProfileService>();
            builder.Services.AddSingleton<VideoService>();
            builder.Services.AddSingleton<NoticiaService>();

            // ==================== VISTAS ====================
            // AUTENTICACIÓN
            builder.Services.AddSingleton<LoginPage>();
            builder.Services.AddSingleton<RegisterPage>();
            builder.Services.AddSingleton<ForgotPasswordPage>();
            builder.Services.AddSingleton<ChangePasswordPage>();
            
            // HOME
            builder.Services.AddSingleton<HomePage>();
            builder.Services.AddSingleton<ProfilePage>();
            
            // VIDEOS
            builder.Services.AddSingleton<VideosPage>();
            
            // NOTICIAS
            builder.Services.AddSingleton<NoticiasPage>();

            // ==================== VIEWMODELS ====================
            // AUTENTICACIÓN
            builder.Services.AddSingleton<LoginViewModel>();
            builder.Services.AddSingleton<RegisterViewModel>();
            builder.Services.AddSingleton<ForgotPasswordViewModel>();
            builder.Services.AddSingleton<ChangePasswordViewModel>();
            
            // HOME
            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<ProfileViewModel>();
            
            // VIDEOS
            builder.Services.AddSingleton<VideosViewModel>();
            
            // NOTICIAS
            builder.Services.AddSingleton<NoticiasViewModel>();
            builder.Services.AddSingleton<NoticiaDetalleViewModel>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
