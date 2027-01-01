namespace StudentGradeManagement.Services;

/// <summary>An expected problem, such as invalid input. The message is shown to the teacher.</summary>
public class AppException(string message) : Exception(message);
