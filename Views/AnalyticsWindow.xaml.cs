using System;
using System.Windows;
using RestaurantApp.Services;
using RestaurantApp.Models;
using System.Data;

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

        Loaded += AnalyticsWindow_Loaded;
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
                    (await _analyticsService.GetPopularDishesAsync()).DefaultView;

                MonthlySalesGrid.ItemsSource =
                    (await _analyticsService.GetMonthlySalesAsync()).DefaultView;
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
        try
        {
            DataTable reportData;
            string reportTitle;
            string reportPeriod;

            if (AnalyticsTabControl.SelectedItem == PopularDishesTab)
            {
                reportTitle = "Популярні страви";
                reportPeriod = "Звіт про популярність страв ресторану";

                reportData = await _analyticsService.GetPopularDishesAsync();
            }
            else if (AnalyticsTabControl.SelectedItem == MonthlySalesTab)
            {
                reportTitle = "Продажі за місяць";
                reportPeriod = "Звіт про місячні продажі ресторану";

                reportData = await _analyticsService.GetMonthlySalesAsync();
            }
            else if (AnalyticsTabControl.SelectedItem == DailySalesTab)
            {
                DateTime selectedDate =
                    DailySalesDatePicker.SelectedDate ?? DateTime.Today;

                reportTitle = "Продажі за день";
                reportPeriod = $"Дата звіту: {selectedDate:dd.MM.yyyy}";

                reportData = await _analyticsService.GetDailySalesAsync(selectedDate);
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
                reportData);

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
