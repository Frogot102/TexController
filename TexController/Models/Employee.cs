namespace TexController.Models;

public class Employee
{
    public int Tab_Number { get; set; }
    public string Dept_Code { get; set; } = string.Empty;
    public string Fio { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public int Chief { get; set; }
    public int RoleId { get; set; }
}