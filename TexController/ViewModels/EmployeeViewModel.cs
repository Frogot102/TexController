using System.Collections.Generic;
using TexController.Models;
using TexController.Services;

namespace TexController.ViewModels;

public class EmployeeViewModel : ViewModelBase
{
    private readonly DatabaseService _dbService = new();
    private List<Employee> _employees = new();

    public List<Employee> Employees
    {
        get => _employees;
        set
        {
            _employees = value;
            OnPropertyChanged();
        }
    }

    public EmployeeViewModel()
    {
        LoadData();
    }

    private void LoadData()
    {
        Employees = _dbService.GetEmployees();
    }
}