using System;
using System.Windows;
using System.Windows.Controls;
using RestaurantApp.Models;
using RestaurantApp.Services;
using System.Threading.Tasks;

namespace RestaurantApp.Views;

public partial class ArchiveIngredientsWindow : Window
{
    private readonly IngredientService _ingredientService;

    public ArchiveIngredientsWindow()
    {
        InitializeComponent();

        _ingredientService = new IngredientService();

        Loaded += ArchiveIngredientsWindow_Loaded;
    }

    private async void ArchiveIngredientsWindow_Loaded(
        object sender, RoutedEventArgs e)
    {
        await LoadArchivedIngredientsAsync();
    }

    private async Task LoadArchivedIngredientsAsync()
    {
        ArchivedIngredientsGrid.ItemsSource =
            await _ingredientService.GetArchivedIngredientsAsync();

        RestoreButton.IsEnabled = false;
        DeleteForeverButton.IsEnabled = false;
    }

    private void ArchivedIngredientsGrid_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        bool isSelected =
            ArchivedIngredientsGrid.SelectedItem is Ingredient;

        RestoreButton.IsEnabled = isSelected;
        DeleteForeverButton.IsEnabled = isSelected;
    }

    private async void RestoreButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (ArchivedIngredientsGrid.SelectedItem is not Ingredient ingredient)
            return;

        var result = MessageBox.Show(
            $"Відновити інгредієнт:\n\n{ingredient.IngredientName}?",
            "Підтвердження відновлення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _ingredientService.RestoreIngredientAsync(
                ingredient.IngredientId);

            MessageBox.Show(
                "Інгредієнт успішно відновлено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedIngredientsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося відновити інгредієнт:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private async void DeleteForeverButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (ArchivedIngredientsGrid.SelectedItem is not Ingredient ingredient)
            return;

        var result = MessageBox.Show(
            $"УВАГА! Ви дійсно хочете назавжди видалити інгредієнт:\n\n" +
            $"{ingredient.IngredientName}?\n\n" +
            "Цю дію неможливо скасувати.",
            "Підтвердження остаточного видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _ingredientService.DeleteIngredientAsync(
                ingredient.IngredientId);

            MessageBox.Show(
                "Інгредієнт назавжди видалено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedIngredientsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося видалити інгредієнт.\n\n" +
                "Можливо, він використовується в рецептах.\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}