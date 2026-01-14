using System;
using System.Windows;
using IdojarasFigyelo.Models;

namespace IdojarasFigyelo {
    public partial class OutdoorMeasurementDialog : Window {
        public OutdoorMeasurement Measurement { get; private set; }

        public OutdoorMeasurementDialog(OutdoorMeasurement existing = null) {
            InitializeComponent();

            if (existing != null) {
                Measurement = new OutdoorMeasurement {
                    Id = existing.Id,
                    Timestamp = existing.Timestamp,
                    Temperature = existing.Temperature,
                    Pressure = existing.Pressure,
                    Precipitation = existing.Precipitation
                };

                DatePicker.SelectedDate = Measurement.Timestamp.Date;
                HourBox.Text = Measurement.Timestamp.ToString("HH:mm");
                TemperatureBox.Text = Measurement.Temperature.ToString();
                PressureBox.Text = Measurement.Pressure.ToString();
                PrecipitationBox.Text = Measurement.Precipitation.ToString();
            } else {
                Measurement = new OutdoorMeasurement();
                DatePicker.SelectedDate = DateTime.Now.Date;
                HourBox.Text = DateTime.Now.ToString("HH:mm");
            }
        }

        private void Ok_Click(object sender, RoutedEventArgs e) {
            if (DatePicker.SelectedDate == null || !TimeSpan.TryParse(HourBox.Text, out TimeSpan time)) {
                MessageBox.Show("Érvénytelen dátum vagy idő.");
                return;
            }

            if (!float.TryParse(TemperatureBox.Text, out float temp) ||
                !float.TryParse(PressureBox.Text, out float pressure) ||
                !float.TryParse(PrecipitationBox.Text, out float precipitation)) {
                MessageBox.Show("Hibás számformátum.");
                return;
            }

            Measurement.Timestamp = DatePicker.SelectedDate.Value.Add(time);
            Measurement.Temperature = temp;
            Measurement.Pressure = pressure;
            Measurement.Precipitation = precipitation;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
            Close();
        }
    }
}
