namespace Crevya.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") ??
            throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString, npgsqlOption => npgsqlOption.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        services.AddIdentityCore<ApplicationUser>(options =>
        {
            options.Password.RequiredLength = 6;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
        })
        .AddRoles<ApplicationRole>()
        .AddEntityFrameworkStores<ApplicationDbContext>();

        services.AddScoped<IHashService, HashService>();
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IIdentityService, IdentityService>();

        services.Configure<AiProvidersOptions>(configuration.GetSection(AiProvidersOptions.SectionName));
        var aiOptions = configuration.GetSection(AiProvidersOptions.SectionName).Get<AiProvidersOptions>() ?? new AiProvidersOptions();

        var geminiApiKey = !string.IsNullOrWhiteSpace(aiOptions.Gemini.ApiKey)
            ? aiOptions.Gemini.ApiKey
            : Environment.GetEnvironmentVariable("GEMINI_API_KEY");

        var geminiClient = string.IsNullOrWhiteSpace(geminiApiKey)
            ? null
            : new Client(apiKey: geminiApiKey);

        foreach (var modelOptions in aiOptions.Gemini.Models)
        {
            var currentModel = modelOptions;
            services.AddTransient<IAiContentProvider>(
                _ => new GeminiContentProvider(geminiClient, currentModel));
        }

        services.AddScoped<IAiProviderOrchestrator, AiProviderOrchestrator>();
        services.AddScoped<IAiImageProvider, MockImageProvider>();

        services.AddSingleton(TimeProvider.System);
        return services;
    }
}

