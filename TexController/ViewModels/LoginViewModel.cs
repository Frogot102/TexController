using Avalonia.Controls;
using TexController.Helpers;
using TexController.ViewModels;
using TexController.Models;
using TexController.Services;

namespace TexController.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly DatabaseService _db = new();
    private string _login = "";
    private string _password = "";
    private string _errorMessage = "";

    public string Login
    {
        get => _login;
        set { _login = value; OnPropertyChanged(); }
    }

    public string Password
    {
        get => _password;
        set { _password = value; OnPropertyChanged(); }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set { _errorMessage = value; OnPropertyChanged(); }
    }

    public void OnLogin(Window window)
    {
        if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите логин и пароль";
            return;
        }

        var user = _db.GetLogins().Find(l => l.LoginName == Login && l.Password == Password);
        if (user == null)
        {
            ErrorMessage = "Неверный логин или пароль";
            return;
        }

        NavigateByRole(window, user.RoleId);
    }

    public void OnGuestLogin(Window window)
    {
        NavigateByRole(window, 1);
    }

    private static void NavigateByRole(Window window, int roleId)
    {
        ViewModelBase vm = roleId switch
        {
            1 => new StudentViewModel(),
            2 => new EmployeeViewModel(),
            3 => new DisciplineViewModel(),
            4 => new ExamViewModel(),
            _ => new StudentViewModel() 
        };

        window.DataContext = vm;
    }
}