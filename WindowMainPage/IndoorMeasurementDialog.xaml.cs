using System;
using System.Windows;
using IdojarasFigyelo.Models;

namespace IdojarasFigyelo {
    public partial class IndoorMeasurementDialog : Window {
        public IndoorMeasurement Measurement { get; private set; }

        private bool isEditMode;

        public IndoorMeasurementDialog(IndoorMeasurement existing = null) {
            InitializeComponent();
            isEditMode = existing != null;

            if (isEditMode) {
                Measurement = new IndoorMeasurement {
                    Id = existing.Id,
                    Timestamp = existing.Timestamp,
                    Temperature = existing.Temperature,
                    Humidity = existing.Humidity
                };

                DatePicker.SelectedDate = Measurement.Timestamp.Date;
                HourBox.Text = Measurement.Timestamp.ToString("HH:mm");
                TemperatureBox.Text = Measurement.Temperature.ToString();
                HumidityBox.Text = Measurement.Humidity.ToString();
            } else {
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
                !float.TryParse(HumidityBox.Text, out float humidity)) {
                MessageBox.Show("Hibás számformátum.");
                return;
            }

            if (isEditMode)
            {
                Measurement.Id = Measurement.Id;
            }
            else
            {
                Measurement = new IndoorMeasurement();
            }
            this.Measurement.Timestamp = DatePicker.SelectedDate.Value.Add(time);
            this.Measurement.Temperature = temp;
            this.Measurement.Humidity = humidity;

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
            Close();
        }
    }
}
