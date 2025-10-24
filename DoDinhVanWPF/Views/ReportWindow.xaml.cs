using System;
using System.Linq;
using System.Windows;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF.Views;

public partial class ReportWindow : Window
{
    public ReportWindow()
    {
        InitializeComponent();
        dpStart.SelectedDate = DateTime.Today.AddDays(-7);
        dpEnd.SelectedDate = DateTime.Today;
    }

    private void OnGenerate(object sender, RoutedEventArgs e)
    {
        var start = dpStart.SelectedDate ?? DateTime.MinValue;
        var end = dpEnd.SelectedDate ?? DateTime.MaxValue;
        var data = AppServices.BookingService.Report(start, end).ToList();
        grid.ItemsSource = data;
    }
}
