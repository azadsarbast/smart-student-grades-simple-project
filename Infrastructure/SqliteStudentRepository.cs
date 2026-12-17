using System.IO;
using Microsoft.Data.Sqlite;
using Smart_Student_Grades_Management.Application;
using Smart_Student_Grades_Management.Domain;

namespace Smart_Student_Grades_Management.Infrastructure;

public sealed class SqliteStudentRepository : IStudentRepository
{
    private readonly string _connectionString;

    public SqliteStudentRepository()
    {
        var dataDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SmartStudentGrades");
        Directory.CreateDirectory(dataDirectory);
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = Path.Combine(dataDirectory, "grades.db")
        }.ToString();

        InitializeDatabase();
    }

    public IReadOnlyList<StudentRecord> GetAll()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, StudentCode, Name, ClassName, Subject, Score, UpdatedAt FROM Students ORDER BY UpdatedAt DESC, Name COLLATE NOCASE;";
        using var reader = command.ExecuteReader();
        var students = new List<StudentRecord>();
        while (reader.Read())
        {
            students.Add(new StudentRecord
            {
                Id = reader.GetInt32(0),
                StudentCode = reader.GetString(1),
                Name = reader.GetString(2),
                ClassName = reader.GetString(3),
                Subject = reader.GetString(4),
                Score = reader.GetDouble(5),
                UpdatedAt = DateTime.Parse(reader.GetString(6), System.Globalization.CultureInfo.InvariantCulture)
            });
        }

        return students;
    }

    public void Add(StudentRecord student)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Students (StudentCode, Name, ClassName, Subject, Score, UpdatedAt) VALUES ($code, $name, $class, $subject, $score, $updated);";
        AddParameters(command, student);
        command.ExecuteNonQuery();
    }

    public void Update(StudentRecord student)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE Students SET StudentCode = $code, Name = $name, ClassName = $class, Subject = $subject, Score = $score, UpdatedAt = $updated WHERE Id = $id;";
        AddParameters(command, student);
        command.Parameters.AddWithValue("$id", student.Id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException("The selected student record no longer exists.");
        }
    }

    public void Delete(int id)
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Students WHERE Id = $id;";
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() == 0)
        {
            throw new InvalidOperationException("The selected student record no longer exists.");
        }
    }

    private SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private void InitializeDatabase()
    {
        using var connection = OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Students (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                StudentCode TEXT NOT NULL,
                Name TEXT NOT NULL,
                ClassName TEXT NOT NULL,
                Subject TEXT NOT NULL,
                Score REAL NOT NULL CHECK (Score >= 0 AND Score <= 100),
                UpdatedAt TEXT NOT NULL
            );
            CREATE INDEX IF NOT EXISTS IX_Students_StudentCode ON Students (StudentCode);
            """;
        command.ExecuteNonQuery();

        command.CommandText = "SELECT COUNT(*) FROM Students;";
        if (Convert.ToInt64(command.ExecuteScalar(), System.Globalization.CultureInfo.InvariantCulture) != 0)
        {
            return;
        }

        var examples = new[]
        {
            new StudentRecord { StudentCode = "ST-2401", Name = "Olivia Chen", ClassName = "Grade 10 · A", Subject = "Mathematics", Score = 94, UpdatedAt = DateTime.Now.AddHours(-2) },
            new StudentRecord { StudentCode = "ST-2402", Name = "Liam Patel", ClassName = "Grade 11 · B", Subject = "Physics", Score = 87, UpdatedAt = DateTime.Now.AddHours(-5) },
            new StudentRecord { StudentCode = "ST-2403", Name = "Sophia Garcia", ClassName = "Grade 10 · A", Subject = "English", Score = 76, UpdatedAt = DateTime.Now.AddDays(-1) },
            new StudentRecord { StudentCode = "ST-2404", Name = "Noah Williams", ClassName = "Grade 12 · A", Subject = "Chemistry", Score = 58, UpdatedAt = DateTime.Now.AddDays(-1) },
            new StudentRecord { StudentCode = "ST-2405", Name = "Amira Hassan", ClassName = "Grade 11 · B", Subject = "Mathematics", Score = 91, UpdatedAt = DateTime.Now.AddDays(-2) },
            new StudentRecord { StudentCode = "ST-2406", Name = "Ethan Kim", ClassName = "Grade 9 · C", Subject = "Biology", Score = 83, UpdatedAt = DateTime.Now.AddDays(-3) }
        };

        foreach (var example in examples)
        {
            using var insert = connection.CreateCommand();
            insert.CommandText = "INSERT INTO Students (StudentCode, Name, ClassName, Subject, Score, UpdatedAt) VALUES ($code, $name, $class, $subject, $score, $updated);";
            AddParameters(insert, example);
            insert.ExecuteNonQuery();
        }
    }

    private static void AddParameters(SqliteCommand command, StudentRecord student)
    {
        command.Parameters.AddWithValue("$code", student.StudentCode);
        command.Parameters.AddWithValue("$name", student.Name);
        command.Parameters.AddWithValue("$class", student.ClassName);
        command.Parameters.AddWithValue("$subject", student.Subject);
        command.Parameters.AddWithValue("$score", student.Score);
        command.Parameters.AddWithValue("$updated", student.UpdatedAt.ToString("O", System.Globalization.CultureInfo.InvariantCulture));
    }
}
