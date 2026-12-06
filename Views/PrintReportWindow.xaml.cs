using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace RestaurantApp.Views;

public partial class PrintReportWindow : Window
{
    public PrintReportWindow(
        string reportTitle,
        string reportPeriod,
        DataTable reportData)
    {
        InitializeComponent();

        ReportTitleTextBlock.Text = reportTitle;
        ReportPeriodTextBlock.Text = reportPeriod;

        ReportDateTextBlock.Text =
            $"Дата формування: {DateTime.Now:dd.MM.yyyy HH:mm}";

        ReportDataGrid.ItemsSource = reportData.DefaultView;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void PrintButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var dialog = new PrintDialog();

            if (dialog.ShowDialog() != true)
                return;

            var originalWidth = ReportPage.Width;

            ReportPage.Width = dialog.PrintableAreaWidth;
            ReportPage.Measure(
                new Size(dialog.PrintableAreaWidth, double.PositiveInfinity));

            ReportPage.Arrange(
                new Rect(0, 0,
                    dialog.PrintableAreaWidth,
                    ReportPage.DesiredSize.Height));

            dialog.PrintVisual(ReportPage, "Звіт RestaurantApp");

            ReportPage.Width = originalWidth;

            MessageBox.Show(
                "Звіт відправлено на друк.",
                "Друк",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Помилка друку:\n\n{ex.Message}",
                "Помилка",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }
}