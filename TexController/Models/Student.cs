namespace TexController.Models;

public class Student
{
    public int Reg_Number { get; set; }
    public string Speciality_Code { get; set; } = string.Empty;
    public string Fio { get; set; } = string.Empty;
    public int RoleId { get; set; } = 1; 
}