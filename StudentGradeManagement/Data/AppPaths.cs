using System.Reflection;

namespace StudentGradeManagement.Data;

/// <summary>Finds the database file the app keeps on this computer.</summary>
public class AppPaths
{
    public const string DatabaseFileName = "StudentGradeManagement.db";

    public string DataFolder { get; }
    public string DatabasePath { get; }
    public string ConnectionString { get; }

    public AppPaths(string dataFolder)
    {
        DataFolder = dataFolder;
        Directory.CreateDirectory(DataFolder);
        DatabasePath = Path.Combine(DataFolder, DatabaseFileName);
        ConnectionString = $"Data Source={DatabasePath};Foreign Keys=True";
    }

    /// <summary>
    /// The project folder that holds StudentGradeManagement.csproj. The build writes
    /// this path into the assembly (see the csproj), so the app and "dotnet ef" both
    /// find it. Returns null when the folder no longer exists on this computer.
    /// </summary>
    public static string? FindProjectFolder()
    {
        var folder = typeof(AppPaths).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(a => a.Key == "ProjectDirectory")?.Value;

        return !string.IsNullOrWhiteSpace(folder) && Directory.Exists(folder) ? folder : null;
    }

    /// <summary>
    /// Keeps the database in the project folder while the project is on this computer,
    /// and uses the normal per-user app data folder otherwise (for example a published copy).
    /// </summary>
    public static string ResolveDataFolder(string appDataFolder) =>
        FindProjectFolder() ?? appDataFolder;
}
