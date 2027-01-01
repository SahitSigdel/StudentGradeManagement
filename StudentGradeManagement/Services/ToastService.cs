namespace StudentGradeManagement.Services;

/// <summary>Shows a short message at the bottom of the window.</summary>
public class ToastService
{
    public string Message { get; private set; } = "";
    public bool IsError { get; private set; }

    public event Action? Changed;

    public void Success(string message) => Show(message, false);
    public void Error(string message) => Show(message, true);
    public void Clear() => Show("", false);

    private void Show(string message, bool isError)
    {
        Message = message;
        IsError = isError;
        Changed?.Invoke();
    }
}
