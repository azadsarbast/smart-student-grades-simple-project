using Smart_Student_Grades_Management.Domain;

namespace Smart_Student_Grades_Management.Application;

public interface IStudentRepository
{
    IReadOnlyList<StudentRecord> GetAll();
    void Add(StudentRecord student);
    void Update(StudentRecord student);
    void Delete(int id);
}
