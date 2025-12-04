using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using TexController.ViewModels;

namespace TexController.Views;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void OnLoginClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && Parent is Window w)
        {
            vm.OnLogin(w);
        }
    }

    private void OnGuestClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm && Parent is Window w)
        {
            vm.OnGuestLogin(w);
        }
    }
}