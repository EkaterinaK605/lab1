using System.Windows;
using System.Windows.Input;

namespace TextListApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        AddCurrentText();
    }

    private void NewItemText_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            AddCurrentText();
            e.Handled = true;
        }
    }

    private void AddCurrentText()
    {
        string text = NewItemText.Text.Trim();
        if (text.Length == 0)
        {
            MessageBox.Show("Введите непустую строку.", "Добавление",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        ItemsList.Items.Add(text);
        NewItemText.Clear();
        NewItemText.Focus();
    }
}
