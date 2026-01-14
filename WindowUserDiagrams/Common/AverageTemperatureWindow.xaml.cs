using System;
using System.Linq;
using System.Windows;
using IdojarasFigyelo.Data;
using IdojarasFigyelo.Services;

namespace IdojarasFigyelo
{
    public partial class AverageTemperatureWindow : Window
    {
        private readonly MeasurementService _service;

        public AverageTemperatureWindow()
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

            DateTime from = StartDatePicker.SelectedDate.Value.Date;
            DateTime to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            var indoorAvg = _service.GetIndoorAverageTemperature(from, to);
            var outdoorAvg = _service.GetOutdoorAverageTemperature(from, to);

            IndoorAvgLabel.Content = $"Belső átlag: {indoorAvg:F2} °C";
            OutdoorAvgLabel.Content = $"Külső átlag: {outdoorAvg:F2} °C";
        }
    }
    //public partial class AverageTemperatureWindow : Window
    //{
    //    public AverageTemperatureWindow(DateTime from, DateTime to)
    //    {
    //        InitializeComponent();
    //        ShowAverage(from, to);
    //    }

    //    private void ShowAverage(DateTime from, DateTime to)
    //    {
    //        using var context = new WeatherDbContext();

    //        var outdoorMeasurements = context.OutdoorMeasurements
    //            .Where(m => m.Timestamp >= from && m.Timestamp <= to)
    //            .ToList();

    //        var indoorMeasurements = context.IndoorMeasurements
    //            .Where(m => m.Timestamp >= from && m.Timestamp <= to)
    //            .ToList();

    //        if (outdoorMeasurements.Count == 0 && indoorMeasurements.Count == 0)
    //        {
    //            ResultText.Text = $"Nincs adat a megadott időszakra ({from:yyyy.MM.dd} - {to:yyyy.MM.dd}).";
    //            return;
    //        }

    //        string result = $"Átlaghőmérsékletek {from:yyyy.MM.dd} és {to:yyyy.MM.dd} között:\n";

    //        if (indoorMeasurements.Count > 0)
    //        {
    //            float indoorAvg = indoorMeasurements.Average(m => m.Temperature);
    //            result += $"- Belső: {indoorAvg:0.0} °C\n";
    //        }
    //        else
    //        {
    //            result += "- Belső: nincs adat\n";
    //        }

    //        if (outdoorMeasurements.Count > 0)
    //        {
    //            float outdoorAvg = outdoorMeasurements.Average(m => m.Temperature);
    //            result += $"- Külső: {outdoorAvg:0.0} °C";
    //        }
    //        else
    //        {
    //            result += "- Külső: nincs adat";
    //        }

    //        ResultText.Text = result;
    //    }

    //    private void Ok_Click(object sender, RoutedEventArgs e)
    //    {
    //        Close();
    //    }
    //}
}