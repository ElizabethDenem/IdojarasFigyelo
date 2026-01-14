using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using IdojarasFigyelo.Data;
using IdojarasFigyelo.Models;
using IdojarasFigyelo.Services;

namespace IdojarasFigyelo
{
    public partial class ComparisonWindow : Window
    {
        private readonly MeasurementService _service;

        public ComparisonWindow()
        {
            InitializeComponent();
            _service = new MeasurementService();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Adj meg kezdő és záró dátumot!", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var from = StartDatePicker.SelectedDate.Value.Date;
            var to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            var comparison = _service.GetDailyMaxComparisonWithTimestamps(from, to);
            ComparisonDataGrid.ItemsSource = comparison;
        }
    }
    //public partial class ComparisonWindow : Window
    //{
    //    private List<ComparisonRow> _rows;

    //    public ComparisonWindow(DateTime from, DateTime to)
    //    {
    //        InitializeComponent();
    //        LoadComparison(from, to);
    //    }

    //    private void LoadComparison(DateTime from, DateTime to)
    //    {
    //        using var context = new WeatherDbContext();

    //        var indoor = context.IndoorMeasurements
    //            .Where(m => m.Timestamp.Date >= from && m.Timestamp.Date <= to)
    //            .GroupBy(m => m.Timestamp.Date)
    //            .Select(g => new { Date = g.Key, Avg = g.Average(m => m.Temperature) });

    //        var outdoor = context.OutdoorMeasurements
    //            .Where(m => m.Timestamp.Date >= from && m.Timestamp.Date <= to)
    //            .GroupBy(m => m.Timestamp.Date)
    //            .Select(g => new { Date = g.Key, Avg = g.Average(m => m.Temperature) });

    //        var joined = indoor.Join(outdoor,
    //            i => i.Date,
    //            o => o.Date,
    //            (i, o) => new ComparisonRow
    //            {
    //                Date = i.Date.ToString("yyyy.MM.dd"),
    //                IndoorTemp = (float)i.Avg,
    //                OutdoorTemp = (float)o.Avg
    //            }).ToList();

    //        _rows = joined;
    //        ComparisonGrid.ItemsSource = _rows;
    //    }

    //    private void ComparisonGrid_LoadingRow(object sender, DataGridRowEventArgs e)
    //    {
    //        if (e.Row.Item is ComparisonRow row)
    //        {
    //            var cells = ComparisonGrid.Columns
    //                .Select(col => col.GetCellContent(e.Row)?.Parent as DataGridCell)
    //                .Where(cell => cell != null)
    //                .ToList();

    //            if (cells.Count > 1 && row.IndoorTemp > row.OutdoorTemp)
    //            {
    //                cells[1].Foreground = Brushes.Red;
    //            }
    //            else if (cells.Count > 2 && row.OutdoorTemp > row.IndoorTemp)
    //            {
    //                cells[2].Foreground = Brushes.Red;
    //            }
    //        }
    //    }
    //}
}
