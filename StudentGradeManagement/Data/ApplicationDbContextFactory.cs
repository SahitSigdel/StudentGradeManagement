using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace StudentGradeManagement.Data;

/// <summary>
/// Lets the "dotnet ef" command build the context without starting the MAUI window.
/// It points at the same database file the app uses, so "dotnet ef database update"
/// and the app's startup migration work on the same database.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        // Same database file the app uses: StudentGradeManagement.db in the project folder.
        // Falls back to the per-user app data folder if the project folder is missing.
        var appDataFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "User Name",
            "com.sgms.studentgrademanagement",
            "Data");
        var dataFolder = AppPaths.ResolveDataFolder(appDataFolder);

        var paths = new AppPaths(dataFolder);
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(paths.ConnectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
