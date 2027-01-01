using System.Net.Mail;
using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Data;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services;

/// <summary>Adds, searches, edits and deletes student records.</summary>
public class StudentService(ApplicationDbContext database)
{
    public List<Student> Search(string? searchText)
    {
        var query = database.Students.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim().ToLower();
            query = query.Where(s =>
                s.StudentNumber.ToLower().Contains(term)
                || s.FullName.ToLower().Contains(term)
                || s.Programme.ToLower().Contains(term)
                || s.Email.ToLower().Contains(term)
                || s.Phone.ToLower().Contains(term));
        }

        return query
            .OrderBy(s => s.FullName)
            .ThenBy(s => s.StudentNumber)
            .ToList();
    }

    public Student Add(Student student)
    {
        Clean(student);
        Validate(student, ignoreStudentId: null);

        var saved = new Student
        {
            StudentNumber = student.StudentNumber,
            FullName = student.FullName,
            Gender = student.Gender,
            DateOfBirth = student.DateOfBirth?.Date,
            Email = student.Email,
            Phone = student.Phone,
            Programme = student.Programme,
            EnrollmentDate = student.EnrollmentDate.Date
        };

        database.Students.Add(saved);
        database.SaveChanges();
        return saved;
    }

    public void Update(int studentId, Student student)
    {
        Clean(student);
        Validate(student, ignoreStudentId: studentId);

        var existing = database.Students.FirstOrDefault(s => s.StudentId == studentId)
            ?? throw new AppException("This student record no longer exists.");

        existing.StudentNumber = student.StudentNumber;
        existing.FullName = student.FullName;
        existing.Gender = student.Gender;
        existing.DateOfBirth = student.DateOfBirth?.Date;
        existing.Email = student.Email;
        existing.Phone = student.Phone;
        existing.Programme = student.Programme;
        existing.EnrollmentDate = student.EnrollmentDate.Date;
        database.SaveChanges();
    }

    public void Delete(int studentId)
    {
        var existing = database.Students.FirstOrDefault(s => s.StudentId == studentId)
            ?? throw new AppException("This student record no longer exists.");

        database.Students.Remove(existing);
        database.SaveChanges();
    }

    private static void Clean(Student student)
    {
        student.StudentNumber = student.StudentNumber.Trim();
        student.FullName = student.FullName.Trim();
        student.Gender = student.Gender.Trim();
        student.Email = student.Email.Trim();
        student.Phone = student.Phone.Trim();
        student.Programme = student.Programme.Trim();
    }

    private void Validate(Student student, int? ignoreStudentId)
    {
        if (student.StudentNumber == "")
            throw new AppException("Enter the student number.");
        if (student.StudentNumber.Length > 20)
            throw new AppException("The student number can have at most 20 characters.");

        var duplicateNumber = database.Students.Any(s =>
            s.StudentNumber == student.StudentNumber
            && s.StudentId != (ignoreStudentId ?? 0));
        if (duplicateNumber)
            throw new AppException($"A student with number {student.StudentNumber} already exists.");

        if (student.FullName == "")
            throw new AppException("Enter the student's full name.");
        if (student.FullName.Length > 100)
            throw new AppException("The full name can have at most 100 characters.");

        if (!Student.Genders.Contains(student.Gender))
            throw new AppException("Select a gender.");

        if (student.DateOfBirth is { } dateOfBirth)
        {
            if (dateOfBirth.Date > DateTime.Today)
                throw new AppException("The date of birth cannot be in the future.");
            if (dateOfBirth.Date < new DateTime(1900, 1, 1))
                throw new AppException("Enter a valid date of birth.");
        }

        if (student.Email != "")
        {
            if (student.Email.Length > 120)
                throw new AppException("The email address can have at most 120 characters.");
            if (!MailAddress.TryCreate(student.Email, out var address) || !address.Host.Contains('.'))
                throw new AppException("Enter a valid email address.");
        }

        if (student.Phone != "")
        {
            if (student.Phone.Length > 30)
                throw new AppException("The phone number can have at most 30 characters.");

            var digitCount = student.Phone.Count(char.IsAsciiDigit);
            var hasOnlyAllowedCharacters = student.Phone.All(c =>
                char.IsAsciiDigit(c) || c is ' ' or '+' or '-' or '(' or ')');
            if (!hasOnlyAllowedCharacters || digitCount is < 7 or > 15)
                throw new AppException("Enter a valid phone number with 7 to 15 digits.");
        }

        if (student.Programme.Length > 100)
            throw new AppException("The programme can have at most 100 characters.");

        if (student.EnrollmentDate == default)
            throw new AppException("Enter the enrolment date.");
        if (student.DateOfBirth is { } birthDate && student.EnrollmentDate.Date < birthDate.Date)
            throw new AppException("The enrolment date cannot be before the date of birth.");
    }
}
