using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace CalculatorApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Operation_Click(object sender, RoutedEventArgs e)
    {
        if (!TryReadNumber(InputA.Text, out double a) || !TryReadNumber(InputB.Text, out double b))
        {
            MessageBox.Show("Введите корректные числа в поля А и Б.", "Проверка данных",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        string operation = (string)((Button)sender).Tag;
        double result;
        switch (operation)
        {
            case "+": result = a + b; break;
            case "-": result = a - b; break;
            case "*": result = a * b; break;
            case "/":
                if (Math.Abs(b) < double.Epsilon)
                {
                    MessageBox.Show("Деление на ноль невозможно.", "Ошибка операции",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                result = a / b;
                break;
            default: return;
        }

        ResultBox.Text = $"{a} {operation} {b} = {result:G10}";
    }

    private static bool TryReadNumber(string text, out double value)
    {
        return double.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out value)
            || double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
