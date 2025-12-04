namespace TexController.Models;

public class Login
{
    public int Id_Login { get; set; }
    public string LoginName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int RoleId { get; set; }
}