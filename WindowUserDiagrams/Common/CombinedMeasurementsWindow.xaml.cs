using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using IdojarasFigyelo.Data;
using IdojarasFigyelo.Models;
using IdojarasFigyelo.Services;

namespace IdojarasFigyelo
{
    public partial class CombinedMeasurementsWindow : Window
    {
        private readonly MeasurementService _service;

        public CombinedMeasurementsWindow()
        {
            InitializeComponent();
            _service = new MeasurementService();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Kérlek adj meg kezdő és záró dátumot!", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime from = StartDatePicker.SelectedDate.Value.Date;
            DateTime to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1); // teljes nap

            var indoor = _service.GetIndoorMeasurements(from, to);
            var outdoor = _service.GetOutdoorMeasurements(from, to);

            IndoorDataGrid.ItemsSource = indoor;
            OutdoorDataGrid.ItemsSource = outdoor;
        }
    }
    //public partial class CombinedMeasurementsWindow : Window
    //{
    //    public CombinedMeasurementsWindow(DateTime from, DateTime to)
    //    {
    //        InitializeComponent();
    //        LoadData(from, to);
    //    }

    //    private void LoadData(DateTime from, DateTime to)
    //    {
    //        using var context = new WeatherDbContext();

    //        var indoor = context.IndoorMeasurements
    //            .Where(m => m.Timestamp >= from && m.Timestamp <= to)
    //            .Select(m => new CombinedMeasurement
    //            {
    //                Source = "Belső",
    //                Timestamp = m.Timestamp,
    //                Temperature = m.Temperature,
    //                Humidity = m.Humidity,
    //                Pressure = null,
    //                Precipitation = null
    //            });

    //        var outdoor = context.OutdoorMeasurements
    //            .Where(m => m.Timestamp >= from && m.Timestamp <= to)
    //            .Select(m => new CombinedMeasurement
    //            {
    //                Source = "Külső",
    //                Timestamp = m.Timestamp,
    //                Temperature = m.Temperature,
    //                Humidity = null,
    //                Pressure = m.Pressure,
    //                Precipitation = m.Precipitation
    //            });

    //        var all = indoor.Concat(outdoor)
    //                        .OrderBy(m => m.Timestamp)
    //                        .ToList();

    //        CombinedGrid.ItemsSource = all;
    //    }
    //}
}
