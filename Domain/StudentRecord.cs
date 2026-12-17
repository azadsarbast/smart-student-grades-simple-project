namespace Smart_Student_Grades_Management.Domain;

public sealed class StudentRecord
{
    public int Id { get; set; }
    public string StudentCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClassName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public double Score { get; set; }
    public bool IsPassing => Score >= 60;
    public string Status => IsPassing ? "Passing" : "Needs support";
    public DateTime UpdatedAt { get; set; }
}
