using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Xml.Linq;
using IdojarasFigyelo.Data;
using IdojarasFigyelo.Models;
using IdojarasFigyelo.Services;

namespace IdojarasFigyelo {
    public partial class MainWindow : Window {
        private string _role = "User";
        private readonly MeasurementService _measurementService;
        private ObservableCollection<IndoorMeasurement> _indoorMeasurements;
        private ObservableCollection<OutdoorMeasurement> _outdoorMeasurements;

        public MainWindow()
        {
            InitializeComponent();
            _measurementService = new MeasurementService();
        }

        public void InitializeWithRole(string role)
        {
            _role = role;
            this.Title += _role == "Admin" ? " – Admin mód" : " – Felhasználói mód";

            LoadData();
            ApplyAccessControl();
        }

        private void MainWindowLoaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            ApplyAccessControl();
        }

        private void ApplyAccessControl()
        {
            if (_role == "User")
            {
                if (ShowPressureModeXmlButton != null)
                    ShowPressureModeXmlButton.Visibility = Visibility.Collapsed;

                if (ShowHumidityChartButton != null)
                    ShowHumidityChartButton.Visibility = Visibility.Collapsed;

                if (ShowTemperaturePieButton != null)
                    ShowTemperaturePieButton.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            _indoorMeasurements = new ObservableCollection<IndoorMeasurement>(_measurementService.GetIndoorMeasurements());
            IndoorDataGrid.ItemsSource = _indoorMeasurements;

            _outdoorMeasurements = new ObservableCollection<OutdoorMeasurement>(_measurementService.GetOutdoorMeasurements());
            OutdoorDataGrid.ItemsSource = _outdoorMeasurements;
        }

        private void AddIndoor_Click(object sender, RoutedEventArgs e) {
            var dialog = new IndoorMeasurementDialog();
            if (dialog.ShowDialog() == true) {
                _measurementService.AddIndoorMeasurement(dialog.Measurement);
                LoadData();
            }
        }

        private void EditIndoor_Click(object sender, RoutedEventArgs e) {
            if (IndoorDataGrid.SelectedItem is IndoorMeasurement selected) {
                var dialog = new IndoorMeasurementDialog(selected);
                if (dialog.ShowDialog() == true) {
                    _measurementService.UpdateIndoorMeasurement(dialog.Measurement);
                    LoadData();
                }
            }
        }

        private void DeleteIndoor_Click(object sender, RoutedEventArgs e) {
            if (IndoorDataGrid.SelectedItem is IndoorMeasurement selected) {
                _measurementService.DeleteIndoorMeasurement(selected.Id);
                LoadData();
            }
        }

        private void AddOutdoor_Click(object sender, RoutedEventArgs e) {
            var dialog = new OutdoorMeasurementDialog();
            if (dialog.ShowDialog() == true) {
                _measurementService.AddOutdoorMeasurement(dialog.Measurement);
                LoadData();
            }
        }

        private void EditOutdoor_Click(object sender, RoutedEventArgs e) {
            if (OutdoorDataGrid.SelectedItem is OutdoorMeasurement selected) {
                var dialog = new OutdoorMeasurementDialog(selected);
                if (dialog.ShowDialog() == true) {
                    _measurementService.UpdateOutdoorMeasurement(dialog.Measurement);
                    LoadData();
                }
            }
        }

        private void DeleteOutdoor_Click(object sender, RoutedEventArgs e) {
            if (OutdoorDataGrid.SelectedItem is OutdoorMeasurement selected) {
                _measurementService.DeleteOutdoorMeasurement(selected.Id);
                LoadData();
            }
        }

        private void ShowCombinedMeasurements_Click(object sender, RoutedEventArgs e)
        {
            var window = new CombinedMeasurementsWindow();
            window.ShowDialog();
        }

        private void ShowAverageTemps_Click(object sender, RoutedEventArgs e)
        {
            var window = new AverageTemperatureWindow();
            window.ShowDialog();
        }

        private void ShowComparison_Click(object sender, RoutedEventArgs e)
        {
            var window = new ComparisonWindow();
            window.ShowDialog();
        }

        private void ShowHumidityChart_Click(object sender, RoutedEventArgs e)
        {
            var chartWindow = new HumidityChartWindow();
            chartWindow.ShowDialog();
        }

        private void ShowTemperatureSpreadPie_Click(object sender, RoutedEventArgs e)
        {
            var window = new TemperatureSpreadPieWindow();
            window.ShowDialog();
        }

        private void ExportPrecipitationXml_Click(object sender, RoutedEventArgs e)
        {
            var exportWindow = new ExportPrecipitationWindow();
            exportWindow.Owner = this;
            exportWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            exportWindow.ShowDialog();
        }

        private void ExportPressureModeXml_Click(object sender, RoutedEventArgs e)
        {
            var measurements = _measurementService.GetAllOutdoorPressureValues();

            if (measurements == null || !measurements.Any())
            {
                MessageBox.Show("Nem találhatóak külső légnyomás adatok exportáláshoz.", "Nincs adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var mode = measurements
                .GroupBy(p => p)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault()?.Key ?? 0;

            string fileName = $"LegnyomasModuszTeljes_{DateTime.Now:yyyyMMdd_HHmm}.xml";
            string relativeFolder = Path.Combine("..", "..", "..", "Exports");
            string folderPath = Path.GetFullPath(relativeFolder);
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, fileName);

            var doc = new XDocument(
                new XElement("Export",
                    new XElement("Datum", DateTime.Now.ToString("yyyy-MM-dd HH:mm")),
                    new XElement("LeggyakoribbLegnyomas", mode.ToString("F2", CultureInfo.InvariantCulture))
                )
            );

            doc.Save(filePath);
            MessageBox.Show($"Exportálás sikeres:\n{filePath}", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Grid_LostFocus(object sender, RoutedEventArgs e)
        {

        }
    }
}
