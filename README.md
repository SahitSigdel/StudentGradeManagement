# SGMS Authentication and Student Management

A Windows desktop app for the Student Grade Management System. It contains the account, sign-in and student management features:

1. **First-run account setup** — create the single teacher account on this computer.
2. **Sign in** — with a username and password, or a quick PIN.
3. **Forgot password / Forgot PIN** — separate pages that reset one credential after checking the security answer.
4. **Account Security** — change the password or PIN, lock the session, and log out.
5. **Dashboard** — the first page after sign in, with a sidebar to move between Dashboard, Students, Subjects and Settings, a gear icon next to Lock for Settings, and a Logout button.
6. **Students** — add, search, edit and delete student records.
7. **Subjects & Assessment Components** — create, edit and delete subjects; add the four assessment component types with max marks and weights; enforce the 100% weighting total and duplicate guards; browse subjects with pagination.

It is built with .NET 10 MAUI Blazor Hybrid and stores the account and students in a local SQLite database through Entity Framework Core. It works without internet.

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
| `/` | Dashboard page with cards linking to Students and Subjects; Settings opens from the gear icon next to Lock in the top bar (only when signed in) |
| `/students` | Student management page: list, search, add, edit and delete (only when signed in) |
| `/subjects` | Subjects and assessment components page: subject CRUD, components, weight check and pagination (only when signed in) |
| `/account` | Settings / account page (only when signed in) |
| session lock | PIN overlay while the app stays open |

## How the code is organised

```
Models/       User.cs, Student.cs, Subject.cs, AssessmentComponent.cs — the database tables
Data/         ApplicationDbContext, AppPaths, ApplicationDbContextFactory and migrations
Services/     AuthService, StudentService, SubjectService, PasswordHasher, AppLogger, ToastService, AppException
Components/
  Layout/     MainLayout, LoginScreen, LockScreen
  Pages/      Dashboard, Students, Subjects, Security (Settings), ForgotPassword, ForgotPin, NotFound
  Shared/     RecoveryCard, ToastMessage
wwwroot/      app.css has all app styling
```

The path of one action, such as adding a student:
`Students.razor` → `StudentService` → `ApplicationDbContext` → `StudentGradeManagement.db`.

## Database and Entity Framework Core

There are four tables:

| Model | Table | What it stores |
|-------|-------|----------------|
| `User` | `Users` | The single teacher account: `UserId`, `Username`, `PasswordHash`, PIN hash (column `PIN`), `Role`, security question and hashed security answer. |
| `Student` | `Students` | `StudentId`, unique `StudentNumber`, `FullName`, `Gender`, `DateOfBirth`, `Email`, `Phone`, `Programme` and `EnrollmentDate`. |
| `Subject` | `Subjects` | `SubjectId`, unique `Code`, `Name` and related assessment components. |
| `AssessmentComponent` | `AssessmentComponents` | `ComponentId`, `SubjectId`, `Name`, `Type`, `MaxMarks` and `WeightPercent`. |

`Users.Username`, `Students.StudentNumber` and `Subjects.Code` are unique, ignoring upper/lower case. Component names and types are unique inside each subject. Deleting a subject deletes its components.

`MauiProgram.cs` registers `AppPaths`, `AppLogger`, the SQLite `ApplicationDbContext`, and the app services. On startup it calls `database.Database.Migrate()` so a new database is created and pending migrations are applied.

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
- Locking keeps the current page open behind the PIN overlay. Logging out returns to sign in.

## Student management rules

- A student needs a unique student number (up to 20 characters), a full name, a gender and an enrolment date.
- Date of birth, email, phone and programme are optional, but when filled in they must be valid.
- Searching filters by student number, full name, programme, email or phone as you type.
- Deleting a student asks for confirmation in the table before removing the record.

## Subject and assessment rules

- A subject needs a unique code (up to 20 characters) and a name (up to 100 characters).
- Component types are limited to **Coursework**, **Practical Exam**, **Group Coursework** and **Unseen Exam**.
- Max marks must be between 1 and 1000; each component weight must be between 1% and 100%.
- Duplicate component names and duplicate component types inside the same subject are blocked.
- A subject can be saved as a draft with weights below 100%, but adding a component that would push the total above 100% is blocked.
- A subject is marked **Complete / Valid** only when its components total exactly 100%.
- Subjects are listed 10 per page with prev/next and page number buttons.

## Libraries

| Library | Licence | Why it is used |
|---------|---------|----------------|
| [.NET MAUI Blazor Hybrid](https://learn.microsoft.com/dotnet/maui/) | MIT | Desktop app with C# and Razor pages. |
| [Entity Framework Core](https://learn.microsoft.com/ef/core/) (`Microsoft.EntityFrameworkCore.Sqlite`, `.Design`, `dotnet-ef`) | MIT | Maps the `User` and `Student` models to the local SQLite database and manages schema migrations. |

## Known limits

- One teacher account on each computer.
- Marks entry, academic history and reports are not implemented yet.
- The database file is not encrypted. Passwords, PINs and security answers are stored only as hashes.
