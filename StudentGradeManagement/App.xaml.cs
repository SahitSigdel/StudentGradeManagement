namespace StudentGradeManagement;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new MainPage())
        {
            Title = "Student Grade Management System",
            Width = 900,
            Height = 720,
            MinimumWidth = 480,
            MinimumHeight = 560
        };
    }
}
