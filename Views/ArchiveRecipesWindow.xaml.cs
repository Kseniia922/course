
using System;
using System.Windows;
using System.Windows.Controls;
using System.Threading.Tasks;
using RestaurantApp.Models;
using RestaurantApp.Services;

namespace RestaurantApp.Views;

public partial class ArchiveRecipesWindow : Window
{
    private readonly RecipeService _recipeService;

    public ArchiveRecipesWindow()
    {
        InitializeComponent();

        _recipeService = new RecipeService();

        Loaded += ArchiveRecipesWindow_Loaded;
    }

    private async void ArchiveRecipesWindow_Loaded(
        object sender, RoutedEventArgs e)
    {
        await LoadArchivedRecipesAsync();
    }

    private async Task LoadArchivedRecipesAsync()
    {
        ArchivedRecipesGrid.ItemsSource =
            await _recipeService.GetArchivedRecipesAsync();

        RestoreButton.IsEnabled = false;
        DeleteForeverButton.IsEnabled = false;
    }

    private void ArchivedRecipesGrid_SelectionChanged(
        object sender, SelectionChangedEventArgs e)
    {
        bool isSelected =
            ArchivedRecipesGrid.SelectedItem is Recipe;

        RestoreButton.IsEnabled = isSelected;
        DeleteForeverButton.IsEnabled = isSelected;
    }

    
    private async void RestoreButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (ArchivedRecipesGrid.SelectedItem is not Recipe recipe)
            return;

        if (recipe.DishId == null)
            return;

        var result = MessageBox.Show(
            $"Відновити весь рецепт страви:\n\n" +
            $"Страва: {recipe.DishName}\n\n" +
            "Усі інгредієнти цієї страви будуть відновлені.",
            "Підтвердження відновлення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _recipeService.RestoreRecipeAsync(
                recipe.DishId.Value);

            MessageBox.Show(
                "Весь рецепт страви успішно відновлено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedRecipesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося відновити рецепт:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }


    
    private async void DeleteForeverButton_Click(
        object sender, RoutedEventArgs e)
    {
        if (ArchivedRecipesGrid.SelectedItem is not Recipe recipe)
            return;

        if (recipe.DishId == null)
            return;

        var result = MessageBox.Show(
            $"УВАГА! Ви дійсно хочете назавжди видалити весь рецепт страви:\n\n" +
            $"Страва: {recipe.DishName}\n\n" +
            "Усі записи інгредієнтів цього рецепта буде видалено.\n\n" +
            "Цю дію неможливо скасувати.",
            "Підтвердження остаточного видалення",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        try
        {
            await _recipeService.DeleteRecipeAsync(
                recipe.DishId.Value);

            MessageBox.Show(
                "Весь рецепт страви назавжди видалено.",
                "Успіх",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            await LoadArchivedRecipesAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не вдалося видалити рецепт:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

}