using System.Windows;
using System.Windows.Input;

namespace Diaries;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Note_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        DragMove();
    }

    private void CloseNote_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
