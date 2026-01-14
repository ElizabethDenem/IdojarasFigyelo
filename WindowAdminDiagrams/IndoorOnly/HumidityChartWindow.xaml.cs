using System;
using System.Globalization;
using System.Windows;
using IdojarasFigyelo.Services;
using LiveChartsCore;
using LiveChartsCore.Painting;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace IdojarasFigyelo
{
    public partial class HumidityChartWindow : Window
    {
        private readonly MeasurementService _service;

        public HumidityChartWindow()
        {
            InitializeComponent();
            _service = new MeasurementService();
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Kérlek adj meg érvényes kezdő és záró dátumot.", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime from = StartDatePicker.SelectedDate.Value.Date;
            DateTime to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            var data = _service.GetDailyHumidityAverage(from, to);

            if (!data.Any())
            {
                MessageBox.Show("A megadott időszakban nincs elérhető páratartalom adat.", "Nincs adat", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var values = data.Select(x => x.Value).ToArray();
            var labels = data.Select(x => x.Date.ToString("yyyy.MM.dd")).ToArray();

            var lineColor = SKColors.SteelBlue;

            HumidityChart.Series = new ISeries[]
            {
            new LineSeries<double>
            {
                Values = values,
                Name = "Átlagos páratartalom (%)",
                GeometrySize = 6,
                Stroke = new SolidColorPaint(lineColor, 2),
                Fill = new SolidColorPaint(lineColor.WithAlpha(50)),
                GeometryFill = new SolidColorPaint(lineColor),
                GeometryStroke = new SolidColorPaint(lineColor)
            }
            };

            HumidityChart.XAxes = new[]
            {
            new Axis
            {
                Labels = labels,
                LabelsRotation = 45,
                Name = "Dátum"
            }
        };

            HumidityChart.YAxes = new[]
            {
            new Axis
            {
                Name = "Páratartalom (%)",
                Labeler = value => value.ToString("F0", CultureInfo.InvariantCulture)
            }
        };
        }
    }
}
