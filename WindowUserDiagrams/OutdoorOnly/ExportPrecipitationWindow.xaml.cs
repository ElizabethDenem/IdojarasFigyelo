using IdojarasFigyelo.Services;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Xml.Linq;
using Path = System.IO.Path;

namespace IdojarasFigyelo
{
    public partial class ExportPrecipitationWindow : Window
    {
        private readonly MeasurementService _service;

        public ExportPrecipitationWindow()
        {
            InitializeComponent();
            _service = new MeasurementService();
        }

        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Kérlek válassz kezdő és záró dátumot.", "Hiányzó adat", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime from = StartDatePicker.SelectedDate.Value.Date;
            DateTime to = EndDatePicker.SelectedDate.Value.Date.AddDays(1).AddTicks(-1);

            double average = _service.GetAveragePrecipitation(from, to);

            string fileName = $"CsapadekExport_{from:yyyyMMdd}_{to:yyyyMMdd}.xml";
            string relativeFolder = Path.Combine("..", "..", "..", "Exports");
            string folderPath = Path.GetFullPath(relativeFolder);
            Directory.CreateDirectory(folderPath);
            string filePath = Path.Combine(folderPath, fileName);

            var doc = new XDocument(
                new XElement("Export",
                    new XElement("Idoszak",
                        new XElement("Kezdete", from.ToString("yyyy-MM-dd")),
                        new XElement("Vege", to.ToString("yyyy-MM-dd"))
                    ),
                    new XElement("AtlagCsapadek", average.ToString("F2", CultureInfo.InvariantCulture))
                )
            );

            doc.Save(filePath);
            MessageBox.Show($"Exportálás sikeres:\n{filePath}", "Siker", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
