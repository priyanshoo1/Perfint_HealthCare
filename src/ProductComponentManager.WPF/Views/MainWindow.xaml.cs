using System.Windows;
using ProductComponentManager.WPF.ViewModels;

namespace ProductComponentManager.WPF.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
