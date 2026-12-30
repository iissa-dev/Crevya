namespace Crevya.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
    {

        var assembly = Assembly.GetExecutingAssembly();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
        });

        services.AddSingleton<IContentTypeStrategy, AdPostStrategy>();
        services.AddSingleton<IContentTypeStrategy, ReelScriptStrategy>();
        services.AddSingleton<IContentTypeStrategy, ArticleToPostStrategy>();
        services.AddSingleton<IContentTypeStrategy, HashtagsAndIdeasStrategy>();
        services.AddSingleton<IPromptBuilder, PromptBuilder>();

        return services;
    }
}