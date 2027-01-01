# SGMS Authentication

A small Windows desktop authentication module for the Student Grade Management System. It contains only the account and sign-in features:

1. **First-run account setup** — create the single teacher account on this computer.
2. **Sign in** — with a username and password, or a quick PIN.
3. **Forgot password / Forgot PIN** — separate pages that reset one credential after checking the security answer.
4. **Account Security** — change the password or PIN, lock the session, and log out.

It is built with .NET 10 MAUI Blazor Hybrid and stores the account in a local SQLite database through Entity Framework Core. It works without internet.

## Run it in JetBrains Rider

1. Open `StudentGradeManagement.sln` in Rider.
2. Wait until Rider has restored the NuGet packages. This needs internet the first time.
3. Choose the **Windows Machine** run configuration and press **Run**.
4. On first launch, create the teacher account.

If the build says a workload is missing, run `dotnet workload install maui-windows` in the Rider terminal.

The database file is created and updated automatically at startup by Entity Framework Core migrations. It lives in the project folder beside `StudentGradeManagement.csproj`:

`StudentGradeManagement\StudentGradeManagement.db`

(If the project folder is not on the computer, for example in a published copy, the app falls back to `C:\Users\<you>\AppData\Local\User Name\com.sgms.studentgrademanagement\Data`.)

**Start again with a new account:** close the app and delete `StudentGradeManagement.db` from the project folder, then launch the app again.

## Screens and routes

| Route | Screen |
|-------|--------|
| any signed-out route | Sign-in card or first-run account setup |
| `/forgot-password` | Forgot Password page |
| `/forgot-pin` | Forgot PIN page |
| `/` or `/account` | Account page (only when signed in) |
| session lock | PIN overlay while the app stays open |

## How the code is organised

```
Models/       User.cs — the single Users table
Data/         ApplicationDbContext, AppPaths, ApplicationDbContextFactory and migrations
Services/     AuthService, PasswordHasher, AppLogger, ToastService, AppException
Components/
  Layout/     MainLayout, LoginScreen, LockScreen
  Pages/      Security (Account), ForgotPassword, ForgotPin, NotFound
  Shared/     RecoveryCard, ToastMessage
wwwroot/      app.css has all authentication styling
```

The path of one action, such as signing in:
`LoginScreen.razor` → `AuthService` → `ApplicationDbContext` → `StudentGradeManagement.db`.

## Database and Entity Framework Core

There is one table:

| Model | Table | What it stores |
|-------|-------|----------------|
| `User` | `Users` | The single teacher account: `UserId`, `Username`, `PasswordHash`, PIN hash (column `PIN`), `Role`, security question and hashed security answer. |

`Users.Username` is unique, ignoring upper/lower case.

`MauiProgram.cs` registers `AppPaths`, `AppLogger`, the SQLite `ApplicationDbContext`, and the authentication services. On startup it calls `database.Database.Migrate()` so a new database is created and pending migrations are applied.

`ApplicationDbContextFactory` points `dotnet ef` at the same database file.

```powershell
dotnet ef migrations add AddSomethingNew --project StudentGradeManagement --startup-project StudentGradeManagement --output-dir Data/Migrations
dotnet ef database update --project StudentGradeManagement --startup-project StudentGradeManagement
```

## Authentication rules

- Passwords need at least 8 characters; PINs need 4–6 digits.
- Passwords, PINs and security answers are stored only as salted PBKDF2-SHA512 hashes (`salt.hash`, 210,000 iterations).
- Five wrong password, PIN or security-answer attempts trigger a 30-second wait.
- **Forgot password** opens `/forgot-password` and changes only the password.
- **Forgot PIN** opens `/forgot-pin` and changes only the PIN.
- Both recovery pages ask for the security answer first and return to the sign-in card after saving.
- Locking keeps the Account page open behind the PIN overlay. Logging out returns to sign in.

## Libraries

| Library | Licence | Why it is used |
|---------|---------|----------------|
| [.NET MAUI Blazor Hybrid](https://learn.microsoft.com/dotnet/maui/) | MIT | Desktop app with C# and Razor pages. |
| [Entity Framework Core](https://learn.microsoft.com/ef/core/) (`Microsoft.EntityFrameworkCore.Sqlite`, `.Design`, `dotnet-ef`) | MIT | Maps the `User` model to the local SQLite database and manages schema migrations. |

## Known limits

- One teacher account on each computer.
- There is no student, subject, marks or reporting code in this version.
- The database file is not encrypted. Passwords, PINs and security answers are stored only as hashes.
