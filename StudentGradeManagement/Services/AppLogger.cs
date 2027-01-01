namespace StudentGradeManagement.Services;

/// <summary>Writes unexpected errors to a text file so they can be investigated later.</summary>
public class AppLogger(string folder)
{
    private readonly string filePath = Path.Combine(folder, "errors.log");

    public void Error(Exception exception)
    {
        try
        {
            Directory.CreateDirectory(folder);
            File.AppendAllText(filePath, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {exception}{Environment.NewLine}");
        }
        catch (IOException)
        {
            // A problem with the log file must never stop the app.
        }
    }
}
