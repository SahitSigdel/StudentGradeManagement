using StudentGradeManagement.Data;

namespace StudentGradeManagement.Services;

public static class ServiceRegistration
{
    /// <summary>
    /// Registers the app services so that pages can ask for them with @inject.
    /// Services that use the database are scoped because they share the window's ApplicationDbContext.
    /// </summary>
    public static void AddAppServices(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<StudentService>();
        services.AddScoped<SubjectService>();
        services.AddSingleton<ToastService>();
    }
}
