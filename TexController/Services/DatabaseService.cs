using System;
using System.Collections.Generic;
using Npgsql;
using TexController.Models;

namespace TexController.Services;

public class DatabaseService
{
    private const string ConnStr = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=EducationalPractice";

    public List<Login> GetLogins()
    {
        var list = new List<Login>();
        using var conn = new NpgsqlConnection(ConnStr);
        conn.Open();
        using var cmd = new NpgsqlCommand("SELECT id_login, login, password, role_id FROM logins", conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Login
            {
                Id_Login = reader.GetInt32(0),
                LoginName = reader.GetString(1),
                Password = reader.GetString(2),
                RoleId = reader.GetInt32(3)
            });
        }
        return list;
    }

    public List<Student> GetStudents()
        => GetList<Student>("SELECT reg_number, speciality_code, fio, role_id FROM student", r =>
            new Student
            {
                Reg_Number = r.GetInt32(0),
                Speciality_Code = r.GetString(1),
                Fio = r.GetString(2),
                RoleId = r.GetInt32(3)
            });

    public List<Employee> GetEmployees()
        => GetList<Employee>("SELECT tab_number, dept_code, fio, position, salary, chief, role_id FROM employee", r =>
            new Employee
            {
                Tab_Number = r.GetInt32(0),
                Dept_Code = r.GetString(1),
                Fio = r.GetString(2),
                Position = r.GetString(3),
                Salary = r.GetDecimal(4),
                Chief = r.GetInt32(5),
                RoleId = r.GetInt32(6)
            });

    public List<Discipline> GetDisciplines()
        => GetList<Discipline>("SELECT code, hours, name, executor_dept FROM discipline", r =>
            new Discipline
            {
                Code = r.GetInt32(0),
                Hours = r.GetInt32(1),
                Name = r.GetString(2),
                Executor_Dept = r.GetString(3)
            });

    public List<Exam> GetExams()
        => GetList<Exam>("SELECT exam_date, discipline_code, student_reg, examiner_tab, classroom, grade FROM exam", r =>
            new Exam
            {
                Exam_Date = r.GetDateTime(0),
                Discipline_Code = r.GetInt32(1),
                Student_Reg = r.GetInt32(2),
                Examiner_Tab = r.GetInt32(3),
                Classroom = r.GetString(4),
                Grade = r.GetInt32(5)
            });

    private List<T> GetList<T>(string sql, Func<NpgsqlDataReader, T> map)
    {
        var list = new List<T>();
        using var conn = new NpgsqlConnection(ConnStr);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            list.Add(map(reader));
        }
        return list;
    }
}