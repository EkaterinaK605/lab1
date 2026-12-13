using System.IO;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace TextFileEditorApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OpenMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenFileDialog dialog = new()
        {
            FileName = "Document",
            DefaultExt = ".txt",
            Filter = "Текстовые документы (*.txt)|*.txt|Все файлы (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            LinesList.Items.Clear();
            using StreamReader reader = new(dialog.FileName, Encoding.UTF8);
            string? line;
            while ((line = reader.ReadLine()) != null)
                LinesList.Items.Add(line);
            StatusText.Text = $"Открыт: {dialog.FileName} ({LinesList.Items.Count} строк)";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Ошибка чтения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveMenuItem_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog dialog = new()
        {
            FileName = "Document",
            DefaultExt = ".txt",
            Filter = "Текстовые документы (*.txt)|*.txt|Все файлы (*.*)|*.*",
            AddExtension = true
        };
        if (dialog.ShowDialog(this) != true)
            return;

        try
        {
            using StreamWriter writer = new(dialog.FileName, false, Encoding.UTF8);
            foreach (object item in LinesList.Items)
                writer.WriteLine(item.ToString());
            StatusText.Text = $"Сохранено: {dialog.FileName}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(ex.Message, "Ошибка записи", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
