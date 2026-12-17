using Smart_Student_Grades_Management.Domain;

namespace Smart_Student_Grades_Management.Application;

public sealed class StudentService(IStudentRepository repository)
{
    public IReadOnlyList<StudentRecord> GetAll() => repository.GetAll();

    public void Save(StudentRecord student)
    {
        ArgumentNullException.ThrowIfNull(student);
        student.StudentCode = Required(student.StudentCode, "Student ID", 30);
        student.Name = Required(student.Name, "Student name", 100);
        student.ClassName = Required(student.ClassName, "Class", 50);
        student.Subject = Required(student.Subject, "Subject", 60);

        if (student.Score is < 0 or > 100 || double.IsNaN(student.Score) || double.IsInfinity(student.Score))
        {
            throw new ArgumentOutOfRangeException(nameof(student.Score), "Score must be between 0 and 100.");
        }

        student.UpdatedAt = DateTime.Now;
        if (student.Id == 0)
        {
            repository.Add(student);
        }
        else
        {
            repository.Update(student);
        }
    }

    public void Delete(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id));
        }

        repository.Delete(id);
    }

    private static string Required(string value, string field, int maxLength)
    {
        var cleaned = value?.Trim() ?? string.Empty;
        if (cleaned.Length == 0 || cleaned.Length > maxLength)
        {
            throw new ArgumentException($"{field} is required and must be at most {maxLength} characters.");
        }

        return cleaned;
    }
}
