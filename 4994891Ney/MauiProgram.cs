using _4994891Ney.Data;
using _4994891Ney.Views;
using Microsoft.Extensions.Logging;

namespace _4994891Ney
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

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<TodoListPage>();
            builder.Services.AddSingleton<TodoItemPage>();

            builder.Services.AddSingleton<TodoItemDatabase>();
            return builder.Build();
        }
    }
}
