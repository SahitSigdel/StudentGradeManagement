using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Services;

namespace StudentGradeManagement.Components;

/// <summary>Shared by all pages: runs an action and shows any problem as a message.</summary>
public abstract class PageBase : ComponentBase
{
    [Inject] protected ToastService Toast { get; set; } = null!;
    [Inject] protected AppLogger Logger { get; set; } = null!;

    /// <summary>Returns true when the action finished without a problem.</summary>
    protected bool Run(Action action, string? successMessage = null)
    {
        try
        {
            action();
            if (successMessage is not null)
                Toast.Success(successMessage);
            return true;
        }
        catch (AppException exception)
        {
            // Expected, for example invalid input. The message explains what to fix.
            Toast.Error(exception.Message);
        }
        catch (DbUpdateException exception)
        {
            // The database refused the change, for example a duplicate or a broken data rule.
            Logger.Error(exception);
            Toast.Error("The database blocked this change because it breaks a data rule, such as a duplicate.");
        }
        catch (Exception exception)
        {
            // Not expected. Log the details and keep the app running.
            Logger.Error(exception);
            Toast.Error("Something went wrong. The details were saved in the error log.");
        }
        return false;
    }
}
