using Microsoft.EntityFrameworkCore;
using StudentGradeManagement.Data;
using StudentGradeManagement.Models;

namespace StudentGradeManagement.Services;

/// <summary>Manages subjects and their assessment components.</summary>
public class SubjectService(ApplicationDbContext database)
{
    public const int MaxWeightTotal = 100;

    public List<Subject> SearchSubjects(string? searchText)
    {
        var query = database.Subjects
            .Include(s => s.Components)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var term = searchText.Trim().ToLower();
            query = query.Where(s => s.Code.ToLower().Contains(term) || s.Name.ToLower().Contains(term));
        }

        return query.OrderBy(s => s.Code).ToList();
    }

    public Subject AddSubject(string code, string name)
    {
        code = code.Trim();
        name = name.Trim();
        ValidateSubject(code, name, ignoreSubjectId: null);

        var subject = new Subject { Code = code, Name = name };
        database.Subjects.Add(subject);
        database.SaveChanges();
        return subject;
    }

    public void UpdateSubject(int subjectId, string code, string name)
    {
        code = code.Trim();
        name = name.Trim();
        ValidateSubject(code, name, ignoreSubjectId: subjectId);

        var existing = database.Subjects.FirstOrDefault(s => s.SubjectId == subjectId)
            ?? throw new AppException("This subject no longer exists.");

        existing.Code = code;
        existing.Name = name;
        database.SaveChanges();
    }

    public void DeleteSubject(int subjectId)
    {
        var existing = database.Subjects.FirstOrDefault(s => s.SubjectId == subjectId)
            ?? throw new AppException("This subject no longer exists.");

        // Components are removed automatically by the cascade delete rule.
        database.Subjects.Remove(existing);
        database.SaveChanges();
    }

    public AssessmentComponent AddComponent(int subjectId, string name, string type, int maxMarks, int weightPercent)
    {
        name = name.Trim();
        type = type.Trim();

        if (!database.Subjects.Any(s => s.SubjectId == subjectId))
            throw new AppException("This subject no longer exists.");

        ValidateComponent(subjectId, name, type, maxMarks, weightPercent, ignoreComponentId: null);

        var component = new AssessmentComponent
        {
            SubjectId = subjectId,
            Name = name,
            Type = type,
            MaxMarks = maxMarks,
            WeightPercent = weightPercent
        };

        database.AssessmentComponents.Add(component);
        database.SaveChanges();
        return component;
    }

    public void UpdateComponent(int componentId, string name, string type, int maxMarks, int weightPercent)
    {
        name = name.Trim();
        type = type.Trim();

        var existing = database.AssessmentComponents.FirstOrDefault(c => c.ComponentId == componentId)
            ?? throw new AppException("This assessment component no longer exists.");

        ValidateComponent(existing.SubjectId, name, type, maxMarks, weightPercent, ignoreComponentId: componentId);

        existing.Name = name;
        existing.Type = type;
        existing.MaxMarks = maxMarks;
        existing.WeightPercent = weightPercent;
        database.SaveChanges();
    }

    public void DeleteComponent(int componentId)
    {
        var existing = database.AssessmentComponents.FirstOrDefault(c => c.ComponentId == componentId)
            ?? throw new AppException("This assessment component no longer exists.");

        database.AssessmentComponents.Remove(existing);
        database.SaveChanges();
    }

    private void ValidateSubject(string code, string name, int? ignoreSubjectId)
    {
        if (code == "")
            throw new AppException("Enter the subject code.");
        if (code.Length > 20)
            throw new AppException("The subject code can have at most 20 characters.");

        var duplicateCode = database.Subjects.Any(s =>
            s.Code == code && s.SubjectId != (ignoreSubjectId ?? 0));
        if (duplicateCode)
            throw new AppException($"A subject with code {code} already exists.");

        if (name == "")
            throw new AppException("Enter the subject name.");
        if (name.Length > 100)
            throw new AppException("The subject name can have at most 100 characters.");
    }

    private void ValidateComponent(int subjectId, string name, string type, int maxMarks, int weightPercent, int? ignoreComponentId)
    {
        if (name == "")
            throw new AppException("Enter the component name.");
        if (name.Length > 100)
            throw new AppException("The component name can have at most 100 characters.");

        if (!AssessmentComponent.Types.Contains(type))
            throw new AppException("Select a component type.");

        if (maxMarks is < 1 or > 1000)
            throw new AppException("Max marks must be between 1 and 1000.");
        if (weightPercent is < 1 or > 100)
            throw new AppException("Weight must be between 1% and 100%.");

        var otherComponents = database.AssessmentComponents
            .Where(c => c.SubjectId == subjectId && c.ComponentId != (ignoreComponentId ?? 0))
            .ToList();

        if (otherComponents.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new AppException($"This subject already has a component named {name}.");
        if (otherComponents.Any(c => string.Equals(c.Type, type, StringComparison.OrdinalIgnoreCase)))
            throw new AppException($"This subject already has a {type} component.");

        var otherTotal = otherComponents.Sum(c => c.WeightPercent);
        if (otherTotal + weightPercent > MaxWeightTotal)
        {
            var remaining = MaxWeightTotal - otherTotal;
            throw new AppException(
                $"The weights would total {otherTotal + weightPercent}%. A subject can have at most 100%"
                + (remaining <= 0 ? "." : $"; only {remaining}% is left."));
        }
    }
}
