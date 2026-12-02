using MySqlConnector;
using StudentRecordSystem.Models;

namespace StudentRecordSystem.Data;

public class StudentRepository
{
    private readonly string connectionString;

    public StudentRepository(IConfiguration config)
    {
        connectionString = config.GetConnectionString("DefaultConnection")!;
    }

    private MySqlConnection Open()
    {
        var conn = new MySqlConnection(connectionString);
        conn.Open();
        return conn;
    }

    // Students joined with their course name
    private const string SelectSql =
        "SELECT s.student_id, s.full_name, s.gender, s.date_of_birth, s.telephone, s.email, " +
        "s.course_id, c.course_name " +
        "FROM students s LEFT JOIN courses c ON s.course_id = c.course_id";

    private static string? Text(MySqlDataReader r, string column)
    {
        if (r[column] == DBNull.Value) return null;
        return r[column].ToString();
    }

    private static Student ReadStudent(MySqlDataReader r)
    {
        var s = new Student();
        s.StudentId = r["student_id"].ToString()!;
        s.FullName = r["full_name"].ToString()!;
        s.Gender = Text(r, "gender");
        s.Telephone = Text(r, "telephone");
        s.Email = Text(r, "email");
        s.CourseName = Text(r, "course_name");

        if (r["date_of_birth"] != DBNull.Value)
            s.DateOfBirth = Convert.ToDateTime(r["date_of_birth"]);

        if (r["course_id"] != DBNull.Value)
            s.CourseId = Convert.ToInt32(r["course_id"]);

        return s;
    }

    private static void AddParameters(MySqlCommand cmd, Student s)
    {
        cmd.Parameters.AddWithValue("@id", s.StudentId);
        cmd.Parameters.AddWithValue("@name", s.FullName);
        cmd.Parameters.AddWithValue("@gender", (object?)s.Gender ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@dob", (object?)s.DateOfBirth ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@phone", (object?)s.Telephone ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@email", (object?)s.Email ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@course", (object?)s.CourseId ?? DBNull.Value);
    }

    // Empty search = all students
    public List<Student> GetAll(string search)
    {
        var list = new List<Student>();
        using var conn = Open();

        string sql = SelectSql;
        if (search != "")
            sql += " WHERE s.student_id LIKE @s OR s.full_name LIKE @s";
        sql += " ORDER BY s.full_name";

        using var cmd = new MySqlCommand(sql, conn);
        if (search != "")
            cmd.Parameters.AddWithValue("@s", "%" + search + "%");

        using var r = cmd.ExecuteReader();
        while (r.Read())
            list.Add(ReadStudent(r));

        return list;
    }

    public Student? GetById(string id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(SelectSql + " WHERE s.student_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var r = cmd.ExecuteReader();
        if (r.Read()) return ReadStudent(r);
        return null;
    }

    public bool Exists(string id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("SELECT COUNT(*) FROM students WHERE student_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    public void Add(Student s)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "INSERT INTO students (student_id, full_name, gender, date_of_birth, telephone, email, course_id) " +
            "VALUES (@id, @name, @gender, @dob, @phone, @email, @course)", conn);
        AddParameters(cmd, s);
        cmd.ExecuteNonQuery();
    }

    // Returns the number of rows changed (0 = student not found)
    public int Update(Student s)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand(
            "UPDATE students SET full_name=@name, gender=@gender, date_of_birth=@dob, " +
            "telephone=@phone, email=@email, course_id=@course WHERE student_id=@id", conn);
        AddParameters(cmd, s);
        return cmd.ExecuteNonQuery();
    }

    public int Delete(string id)
    {
        using var conn = Open();
        using var cmd = new MySqlCommand("DELETE FROM students WHERE student_id = @id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteNonQuery();
    }

    public List<Course> GetCourses()
    {
        var list = new List<Course>();
        using var conn = Open();
        using var cmd = new MySqlCommand("SELECT course_id, course_name FROM courses ORDER BY course_name", conn);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            var c = new Course();
            c.CourseId = Convert.ToInt32(r["course_id"]);
            c.CourseName = r["course_name"].ToString()!;
            list.Add(c);
        }
        return list;
    }
}