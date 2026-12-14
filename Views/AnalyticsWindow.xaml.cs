using System;
using System.Windows;
using RestaurantApp.Services;
using RestaurantApp.Models;
using System.Data;
using System.Windows.Controls;

namespace RestaurantApp.Views;

public partial class AnalyticsWindow : Window
{
    private readonly AnalyticsService _analyticsService;
    private readonly CategoryService _categoryService;

    public AnalyticsWindow()
    {
        InitializeComponent();

        _analyticsService = new AnalyticsService();
        _categoryService = new CategoryService();
        // Дата за замовченням
        DailySalesDatePicker.SelectedDate = DateTime.Today;
        InitializeReportFilters();

        Loaded += AnalyticsWindow_Loaded;
    }

    // Перемикання вибору місяця та року
    private void MonthlyPeriodComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!IsInitialized)
            return;

        bool isMonthSelected =
            MonthlyPeriodComboBox.SelectedIndex == 0;

        MonthlyMonthLabel.Visibility = isMonthSelected
            ? Visibility.Visible
            : Visibility.Collapsed;

        MonthlyMonthComboBox.Visibility = isMonthSelected
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private decimal GetTotalRevenue(DataTable report)
    {
        decimal total = 0;

        foreach (DataRow row in report.Rows)
        {
            if (row["Загальна сума"] != DBNull.Value)
            {
                total += Convert.ToDecimal(row["Загальна сума"]);
            }
        }

        return total;
    }

    private void PopularPeriodComboBox_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (!IsInitialized)
            return;

        bool isMonthSelected =
            PopularPeriodComboBox.SelectedIndex == 0;

        PopularMonthLabel.Visibility = isMonthSelected
            ? Visibility.Visible
            : Visibility.Collapsed;

        PopularMonthComboBox.Visibility = isMonthSelected
            ? Visibility.Visible
            : Visibility.Collapsed;
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        AppSession.CurrentUser = null;

        var loginWindow = new LoginWindow();
        loginWindow.Show();

        Close();
    }

    // Формування звіту за обрану дату
    private async void DailySalesButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (DailySalesDatePicker.SelectedDate is not DateTime selectedDate)
        {
            MessageBox.Show("Оберіть дату для звіту.");
            return;
        }

        try
        {
            var report = await _analyticsService.GetDailySalesAsync(
                selectedDate);

            DailySalesGrid.ItemsSource = report.DefaultView;
            DailyRevenueTextBlock.Text = $"Повна виручка: {GetTotalRevenue(report):N2} грн";

            if (report.Rows.Count == 0)
            {
                MessageBox.Show(
                    "За обрану дату продажів не знайдено.",
                    "Інформація",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка формування звіту:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }


    // Заповнення списків років та місяців
    
    private void InitializeReportFilters()
    {
        int currentYear = DateTime.Today.Year;

        for (int year = currentYear; year >= currentYear - 5; year--)
        {
            PopularYearComboBox.Items.Add(year);
            MonthlyYearComboBox.Items.Add(year);
        }

        PopularYearComboBox.SelectedItem = currentYear;
        MonthlyYearComboBox.SelectedItem = currentYear;

        string[] months =
        {
            "Січень", "Лютий", "Березень",
            "Квітень", "Травень", "Червень",
            "Липень", "Серпень", "Вересень",
            "Жовтень", "Листопад", "Грудень"
        };

        for (int i = 0; i < months.Length; i++)
        {
            PopularMonthComboBox.Items.Add(
                new ComboBoxItem
                {
                    Content = months[i],
                    Tag = i + 1
                });

            MonthlyMonthComboBox.Items.Add(
                new ComboBoxItem
                {
                    Content = months[i],
                    Tag = i + 1
                });
        }

        PopularMonthComboBox.SelectedIndex = DateTime.Today.Month - 1;
        MonthlyMonthComboBox.SelectedIndex = DateTime.Today.Month - 1;
    }


    // Основні таблиці аналітики
    private async void AnalyticsWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        var user = AppSession.CurrentUser;

        // Перевірка доступу до аналітики
        if (user == null ||
            (user.Role != "Director" && user.Role != "Admin"))
        {
            MessageBox.Show(
                "У вас немає прав для перегляду цього розділу.",
                "Доступ заборонено",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            var window = new DashboardWindow();
            window.Show();
            Close();
            return;
        }

        // Для адміна залишаєио лише зміни цін
        if (user.Role == "Admin")
        {
            PopularDishesTab.Visibility = Visibility.Collapsed;
            MonthlySalesTab.Visibility = Visibility.Collapsed;
            DailySalesTab.Visibility = Visibility.Collapsed;
            SalesNavButton.Visibility = Visibility.Collapsed;
            PrintReportButton.Visibility = Visibility.Collapsed;

            AnalyticsTabControl.SelectedItem = PriceChangeTab;

            AnalyticsNavButton.Content = "₴    Зміна цін";

            AnalyticsTitleTextBlock.Text = "Зміна цін";
            AnalyticsSubtitleTextBlock.Text =
                "Керування цінами страв за категоріями";
        }

        try
        {
            // Категорії для директора та адміна
            var categories = await _categoryService.GetCategoriesAsync();
            PriceCategoryComboBox.ItemsSource = categories;

            // Звіти тільки для директора
            if (user.Role == "Director")
            {
                PopularDishesGrid.ItemsSource =
                    (await _analyticsService.GetPopularDishesAsync(
                        (int)PopularYearComboBox.SelectedItem,
                        DateTime.Today.Month)).DefaultView;

                
                MonthlySalesGrid.ItemsSource =
                    (await _analyticsService.GetTotalSalesAsync(
                        (int)MonthlyYearComboBox.SelectedItem,
                        DateTime.Today.Month)).DefaultView;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка завантаження аналітики:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }


    // Формування звіту про популярні страви
    private async void PopularDishesButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (PopularYearComboBox.SelectedItem == null)
        {
            MessageBox.Show("Оберіть рік.");
            return;
        }

        int year = (int)PopularYearComboBox.SelectedItem;

        int? month = null;

        if (PopularPeriodComboBox.SelectedIndex == 0)
        {
            if (PopularMonthComboBox.SelectedItem is not ComboBoxItem selectedMonth)
            {
                MessageBox.Show("Оберіть місяць.");
                return;
            }

            month = (int)selectedMonth.Tag;
        }

        try
        {
            var report = await _analyticsService.GetPopularDishesAsync(
                year,
                month);

            PopularDishesGrid.ItemsSource = report.DefaultView;

            if (report.Rows.Count == 0)
            {
                MessageBox.Show(
                    "За обраний період даних не знайдено.",
                    "Інформація",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка формування звіту:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }


    // Формування звіту про продажі за місяцями
    
    private async void MonthlySalesButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (MonthlyYearComboBox.SelectedItem == null)
        {
            MessageBox.Show("Оберіть рік.");
            return;
        }

        int year = (int)MonthlyYearComboBox.SelectedItem;

        int? month = null;

        if (MonthlyPeriodComboBox.SelectedIndex == 0)
        {
            if (MonthlyMonthComboBox.SelectedItem is not ComboBoxItem selectedMonth)
            {
                MessageBox.Show("Оберіть місяць.");
                return;
            }

            month = (int)selectedMonth.Tag;
        }

        try
        {
            var report = await _analyticsService.GetTotalSalesAsync(
                year,
                month);

            MonthlySalesGrid.ItemsSource = report.DefaultView;
            MonthlyRevenueTextBlock.Text = $"Повна виручка: {GetTotalRevenue(report):N2} грн";

            if (report.Rows.Count == 0)
            {
                MessageBox.Show(
                    "За обраний період продажів не знайдено.",
                    "Інформація",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка формування звіту:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    
    private async void RaisePricesButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (PriceCategoryComboBox.SelectedValue == null)
        {
            MessageBox.Show("Оберіть категорію страв.");
            return;
        }

        if (!decimal.TryParse(
                PricePercentTextBox.Text,
                out decimal percent) ||
            percent == 0 ||
            percent <= -100 ||
            percent > 100)
        {
            MessageBox.Show(
                "Введіть відсоток від -99.99 до 100 (крім 0).");
            return;
        }

        string categoryName =
            PriceCategoryComboBox.SelectedValue.ToString()!;
        
        string action = percent > 0
            ? "Підвищити"
            : "Знизити";
        
        decimal absolutePercent = Math.Abs(percent);

        var result = MessageBox.Show(
            $"{action} ціни на {absolutePercent}% для категорії «{categoryName}»?",
            "Підтвердження",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _analyticsService.RaisePricesAsync(
                categoryName,
                percent);

            MessageBox.Show(
                "Ціни успішно змінено.",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка зміни цін:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }


    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new DashboardWindow();
        window.Show();
        Close();
    }

    private void EmployeesButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new MainWindow();
        window.Show();
        Close();
    }

    private void MenuButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new DishWindow();
        window.Show();
        Close();
    }

    private void IngredientButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new IngredientWindow();
        window.Show();
        Close();
    }

    private void RecipeButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new RecipeWindow();
        window.Show();
        Close();
    }

    private void SalesButton_Click(object sender, RoutedEventArgs e)
    {
        var window = new SalesWindow();
        window.Show();
        Close();
    }

    private void AnalyticsButton_Click(object sender, RoutedEventArgs e)
    {
        // Раздел уже открыт.
    }

    
    private async void PrintReportButton_Click(object sender, RoutedEventArgs e)
    {
        decimal? totalRevenue = null;
        try
        {
            DataTable reportData;
            string reportTitle;
            string reportPeriod;

            if (AnalyticsTabControl.SelectedItem == PopularDishesTab)
            {
                reportTitle = "Популярні страви";
                reportPeriod = "Звіт про популярність страв ресторану";

                int year = (int)PopularYearComboBox.SelectedItem;

                int? month = PopularPeriodComboBox.SelectedIndex == 0
                    ? (int)((ComboBoxItem)PopularMonthComboBox.SelectedItem).Tag
                    : null;

                reportTitle = "Популярні страви";

                reportPeriod = month.HasValue
                    ? $"Період: {month:00}.{year}"
                    : $"Період: {year}";

                reportData = await _analyticsService.GetPopularDishesAsync(
                    year,
                    month);
            }
        
            
            else if (AnalyticsTabControl.SelectedItem == MonthlySalesTab)
            {
                int year = (int)MonthlyYearComboBox.SelectedItem;

                int? month = MonthlyPeriodComboBox.SelectedIndex == 0
                    ? (int)((ComboBoxItem)MonthlyMonthComboBox.SelectedItem).Tag
                    : null;

                reportTitle = "Загальні продажі";

                reportPeriod = month.HasValue
                    ? $"Період: {month:00}.{year}"
                    : $"Період: {year}";

                var allSales = await _analyticsService.GetTotalSalesAsync(
                    year,
                    month);

                // Якщо вибрані рядки, друкуємо тільки їх
                if (MonthlySalesGrid.SelectedItems.Count > 0)
                {
                    reportData = allSales.Clone();

                    foreach (DataRowView selectedRow in MonthlySalesGrid.SelectedItems)
                    {
                        reportData.ImportRow(selectedRow.Row);
                    }

                    reportPeriod += " (вибрані рядки)";
                }
                else
                {
                    reportData = allSales;
                }
                totalRevenue = GetTotalRevenue(reportData);
            }

            else if (AnalyticsTabControl.SelectedItem == DailySalesTab)
            {
                DateTime selectedDate =
                    DailySalesDatePicker.SelectedDate ?? DateTime.Today;

                reportTitle = "Продажі за день";
                reportPeriod = $"Дата звіту: {selectedDate:dd.MM.yyyy}";

                reportData = await _analyticsService.GetDailySalesAsync(selectedDate);
                totalRevenue = GetTotalRevenue(reportData);
            }
            else
            {
                MessageBox.Show(
                    "Для цієї вкладки формування звіту недоступне.",
                    "Друк звіту",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            if (reportData.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Немає даних для формування звіту.",
                    "Друк звіту",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                return;
            }

            var printWindow = new PrintReportWindow(
                reportTitle,
                reportPeriod,
                reportData,
                totalRevenue);

            printWindow.ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося сформувати звіт:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
