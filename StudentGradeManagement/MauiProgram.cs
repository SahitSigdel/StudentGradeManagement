using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StudentGradeManagement.Data;
using StudentGradeManagement.Services;

namespace StudentGradeManagement;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // Use the same number format (12.5, not 12,5) on every computer.
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts => fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular"));

        builder.Services.AddMauiBlazorWebView();

        // The SQLite file lives in the project folder: ...\StudentGradeManagement\StudentGradeManagement.db
        // (or in C:\Users\<you>\AppData\Local\... if the project folder is not on this computer).
        var paths = new AppPaths(AppPaths.ResolveDataFolder(FileSystem.AppDataDirectory));
        builder.Services.AddSingleton(paths);
        builder.Services.AddSingleton(new AppLogger(FileSystem.AppDataDirectory));

        // Entity Framework Core stores everything in one local SQLite file: StudentGradeManagement.db.
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(paths.ConnectionString));

        builder.Services.AddAppServices();

#if DEBUG
        builder.Services.AddBlazorWebViewDeveloperTools();
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();

        // Create the database file on first run and apply any new migrations.
        using (var scope = app.Services.CreateScope())
        {
            var database = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            database.Database.Migrate();
        }

        return app;
    }
}
