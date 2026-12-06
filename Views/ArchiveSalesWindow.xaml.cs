using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;

namespace RestaurantApp.Views;

public partial class ArchiveSalesWindow : Window
{
    private readonly ExpenseService _expenseService;

    public ArchiveSalesWindow()
    {
        InitializeComponent();

        _expenseService = new ExpenseService();

        Loaded += ArchiveSalesWindow_Loaded;
    }

    private async void ArchiveSalesWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await LoadArchivedSalesAsync();
    }

    private async Task LoadArchivedSalesAsync()
    {
        ArchivedSalesGrid.ItemsSource =
            await _expenseService.GetArchivedExpensesAsync();

        RestoreButton.IsEnabled = false;
        DeleteForeverButton.IsEnabled = false;
    }

    private void ArchivedSalesGrid_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        bool isSelected = ArchivedSalesGrid.SelectedItem is Expense;

        RestoreButton.IsEnabled = isSelected;
        DeleteForeverButton.IsEnabled = isSelected;
    }

    private async void RestoreButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedSalesGrid.SelectedItem is not Expense expense)
            return;

        var result = MessageBox.Show(
            $"Відновити запис про продаж?\n\n" +
            $"Страва: {expense.DishName}\n" +
            $"Дата: {expense.DateExpense:dd.MM.yyyy}\n" +
            $"Продані порції: {expense.PortionsSold}",
            "Підтвердження відновлення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _expenseService.RestoreExpenseAsync(expense.ExpenseId);

            MessageBox.Show(
                "Запис про продаж успішно відновлено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedSalesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося відновити запис:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void DeleteForeverButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedSalesGrid.SelectedItem is not Expense expense)
            return;

        var result = MessageBox.Show(
            $"УВАГА! Ви дійсно хочете назавжди видалити запис про продаж?\n\n" +
            $"Страва: {expense.DishName}\n" +
            $"Дата: {expense.DateExpense:dd.MM.yyyy}\n" +
            $"Продані порції: {expense.PortionsSold}\n\n" +
            "Цю дію неможливо скасувати.",
            "Підтвердження остаточного видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _expenseService.DeleteExpenseAsync(expense.ExpenseId);

            MessageBox.Show(
                "Запис про продаж назавжди видалено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedSalesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося видалити запис:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}