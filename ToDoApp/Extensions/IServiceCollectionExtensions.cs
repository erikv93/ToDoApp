namespace ToDoApp.Extensions;

public static class IServiceCollectionExtensions
{
    public static IServiceCollection AddPageWithViewModel<Page, VM>(this IServiceCollection services) where Page : ContentPage where VM : class
    {
        services.AddTransient<Page>();
        services.AddSingleton<VM>();
        return services;
    }
}
