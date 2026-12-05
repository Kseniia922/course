using System;
using System.Windows;
using RestaurantApp.Models;
using RestaurantApp.Services;
using System.Threading.Tasks;

namespace RestaurantApp.Views;

public partial class ArchiveEmployeesWindow : Window
{
    private readonly EmployeeService _employeeService;

    public ArchiveEmployeesWindow()
    {
        InitializeComponent();

        _employeeService = new EmployeeService();

        RestoreButton.IsEnabled = false;
        DeleteForeverButton.IsEnabled = false;

        Loaded += ArchiveEmployeesWindow_Loaded;
    }

    private async void ArchiveEmployeesWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await LoadArchivedEmployeesAsync();
    }

    private async Task LoadArchivedEmployeesAsync()
    {
        try
        {
            ArchivedEmployeesGrid.ItemsSource =
                await _employeeService.GetArchivedEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка завантаження архіву:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ArchivedEmployeesGrid_SelectionChanged(
        object sender,
        System.Windows.Controls.SelectionChangedEventArgs e)
    {
        bool hasSelection = ArchivedEmployeesGrid.SelectedItem != null;

        RestoreButton.IsEnabled = hasSelection;
        DeleteForeverButton.IsEnabled = hasSelection;
    }

    private async void RestoreButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedEmployeesGrid.SelectedItem is not Employee selectedEmployee)
        {
            return;
        }

        var result = MessageBox.Show(
            $"Відновити працівника:\n\n{selectedEmployee.EmployeeFullname}?",
            "Підтвердження відновлення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _employeeService.RestoreEmployeeAsync(
                selectedEmployee.EmployeeId);

            MessageBox.Show(
                "Працівника успішно відновлено!",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка відновлення працівника:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void DeleteForeverButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedEmployeesGrid.SelectedItem is not Employee selectedEmployee)
        {
            return;
        }

        var result = MessageBox.Show(
            $"Ви дійсно хочете назавжди видалити працівника:\n\n" +
            $"{selectedEmployee.EmployeeFullname}?\n\n" +
            "Цю дію неможливо скасувати!",
            "Підтвердження остаточного видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _employeeService.DeleteArchivedEmployeeAsync(
                selectedEmployee.EmployeeId);

            MessageBox.Show(
                "Працівника остаточно видалено!",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedEmployeesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка остаточного видалення:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
