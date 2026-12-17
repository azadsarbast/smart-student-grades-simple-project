using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Smart_Student_Grades_Management.Application;
using Smart_Student_Grades_Management.Domain;

namespace Smart_Student_Grades_Management.Presentation;

public sealed class MainViewModel(StudentService studentService) : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<StudentRecord> Students { get; } = [];
    public ObservableCollection<SubjectSummary> Subjects { get; } = [];
    public int StudentCount => Students.Select(student => student.StudentCode).Distinct(StringComparer.OrdinalIgnoreCase).Count();
    public int GradeCount => Students.Count;
    public double AverageScore => Students.Count == 0 ? 0 : Students.Average(student => student.Score);
    public int PassingRate => Students.Count == 0 ? 0 : (int)Math.Round(Students.Count(student => student.Score >= 60) * 100d / Students.Count);
    public int AtRiskCount => Students.Count(student => student.Score < 60);

    public void Refresh()
    {
        Students.Clear();
        foreach (var student in studentService.GetAll())
        {
            Students.Add(student);
        }

        Subjects.Clear();
        foreach (var subject in Students
                     .GroupBy(student => student.Subject, StringComparer.CurrentCultureIgnoreCase)
                     .Select(group => new SubjectSummary
                     {
                         Name = group.Key,
                         Average = group.Average(student => student.Score),
                         StudentCount = group.Count()
                     })
                     .OrderByDescending(summary => summary.Average))
        {
            Subjects.Add(subject);
        }

        OnPropertyChanged(nameof(StudentCount));
        OnPropertyChanged(nameof(GradeCount));
        OnPropertyChanged(nameof(AverageScore));
        OnPropertyChanged(nameof(PassingRate));
        OnPropertyChanged(nameof(AtRiskCount));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
