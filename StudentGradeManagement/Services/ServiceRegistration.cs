using StudentGradeManagement.Data;

namespace StudentGradeManagement.Services;

public static class ServiceRegistration
{
    /// <summary>
    /// Registers the authentication services so that pages can ask for them with @inject.
    /// AuthService is scoped because it shares the window's ApplicationDbContext.
    /// </summary>
    public static void AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddSingleton<ToastService>();
    }
}
