using Microsoft.Extensions.Logging;
using ToDoApp.Extensions;
using ToDoApp.Models;
using ToDoApp.Pages.AddToDoItem;
using ToDoApp.Services;

namespace ToDoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.Services.AddSingleton<IToDoItemStore, ToDoItemStore>();
        builder.Services.AddPageWithViewModel<MainPage, MainPageViewModel>();
        builder.Services.AddPageWithViewModel<AddToDoItemPage, AddToDoItemPageViewModel>();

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

        return builder.Build();
    }
}
