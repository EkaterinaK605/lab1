using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace DateDifferenceApp;

public partial class MainWindow : Window
{
    private bool _ready;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        int currentYear = DateTime.Today.Year;
        for (int year = 1900; year <= currentYear; year++)
            YearBox.Items.Add(year);

        string[] months = CultureInfo.GetCultureInfo("ru-RU").DateTimeFormat.MonthNames;
        for (int month = 0; month < 12; month++)
            MonthBox.Items.Add(char.ToUpper(months[month][0]) + months[month][1..]);

        DayBox.IsEnabled = false;
        ResultText.Text = "Сначала выберите год и месяц — затем станет доступен день.";
        _ready = true;
    }

    private void YearOrMonth_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready)
            return;

        DayBox.Items.Clear();
        DayBox.IsEnabled = false;
        if (YearBox.SelectedItem is int year && MonthBox.SelectedIndex >= 0)
        {
            int month = MonthBox.SelectedIndex + 1;
            for (int day = 1; day <= DateTime.DaysInMonth(year, month); day++)
                DayBox.Items.Add(day);
            DayBox.IsEnabled = true;
            ResultText.Text = $"В {year} году в месяце «{MonthBox.SelectedItem}» {DayBox.Items.Count} дней. Выберите день.";
        }
    }

    private void DayBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_ready || YearBox.SelectedItem is not int year || MonthBox.SelectedIndex < 0 || DayBox.SelectedItem is not int day)
            return;

        DateTime selected = new(year, MonthBox.SelectedIndex + 1, day);
        DateTime today = DateTime.Today;
        if (selected > today)
        {
            MessageBox.Show("Выбранная дата находится в будущем.", "Проверка даты",
                MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        (int years, int months, int days) = GetElapsed(selected, today);
        string message = $"С {selected:dd.MM.yyyy} по {today:dd.MM.yyyy} прошло:\n{years} лет, {months} месяцев и {days} дней.";
        ResultText.Text = message;
        MessageBox.Show(message, "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    public static (int Years, int Months, int Days) GetElapsed(DateTime start, DateTime end)
    {
        int years = end.Year - start.Year;
        int months = end.Month - start.Month;
        int days = end.Day - start.Day;

        if (days < 0)
        {
            months--;
            DateTime previousMonth = new DateTime(end.Year, end.Month, 1).AddDays(-1);
            days += DateTime.DaysInMonth(previousMonth.Year, previousMonth.Month);
        }
        if (months < 0)
        {
            years--;
            months += 12;
        }
        return (years, months, days);
    }
}
