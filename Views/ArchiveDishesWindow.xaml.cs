using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using RestaurantApp.Models;
using RestaurantApp.Services;

namespace RestaurantApp.Views;

public partial class ArchiveDishesWindow : Window
{
    private readonly DishService _dishService;

    public ArchiveDishesWindow()
    {
        InitializeComponent();

        _dishService = new DishService();

        RestoreButton.IsEnabled = false;
        DeleteForeverButton.IsEnabled = false;

        Loaded += ArchiveDishesWindow_Loaded;
    }

    private async void ArchiveDishesWindow_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await LoadArchivedDishesAsync();
    }

    private async Task LoadArchivedDishesAsync()
    {
        try
        {
            ArchivedDishesGrid.ItemsSource =
                await _dishService.GetArchivedDishesAsync();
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

    private void ArchivedDishesGrid_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        bool hasSelection = ArchivedDishesGrid.SelectedItem != null;

        RestoreButton.IsEnabled = hasSelection;
        DeleteForeverButton.IsEnabled = hasSelection;
    }

    private async void RestoreButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedDishesGrid.SelectedItem is not Dish selectedDish)
        {
            return;
        }

        var result = MessageBox.Show(
            $"Відновити страву:\n\n{selectedDish.DishName}?",
            "Підтвердження відновлення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            await _dishService.RestoreDishAsync(selectedDish.DishId);

            MessageBox.Show(
                "Страву успішно відновлено!",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedDishesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка відновлення страви:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void DeleteForeverButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (ArchivedDishesGrid.SelectedItem is not Dish selectedDish)
        {
            return;
        }

        var result = MessageBox.Show(
            $"Ви дійсно хочете назавжди видалити страву:\n\n" +
            $"{selectedDish.DishName}?\n\n" +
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
            await _dishService.DeleteDishAsync(selectedDish.DishId);

            MessageBox.Show(
                "Страву остаточно видалено!",
                "Готово",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedDishesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося остаточно видалити страву:\n\n{ex.Message}\n\n" +
                "Можливо, ця страва використовується в рецептах або продажах.",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}
