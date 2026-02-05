using System.Windows;
using MiniDashboard.App.ViewModels;

namespace MiniDashboard.App.Views;

public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
