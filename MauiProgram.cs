
using Microsoft.Extensions.Logging;
using MyBuyalotApp.Service;

namespace MyBuyalotApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>();

            string dbName = "buyalot.db3";
            string folder = FileSystem.AppDataDirectory;
            string dbPath = Path.Combine(folder, dbName);

#if DEBUG
    		builder.Logging.AddDebug();
            builder.Services.AddSingleton(new DatabaseService(dbPath));

            builder.Services.AddTransient<Views.LoginPage>();
            builder.Services.AddTransient<Views.RegisterationPage>();
            builder.Services.AddTransient<Views.MainPage>();
            builder.Services.AddTransient<Views.AddPorductPage>();
            builder.Services.AddTransient<Views.ViewProduuctPage>();
            builder.Services.AddTransient<Views.CartPage>();
#endif

            return builder.Build();
        }
    }
}
