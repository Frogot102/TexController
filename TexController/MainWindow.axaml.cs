using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using TexController.ViewModels;

namespace TexController;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        DataContext = new LoginViewModel();
    }

    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}