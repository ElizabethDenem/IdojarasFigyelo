using System.Configuration;
using System.Data;
using System.Windows;
using IdojarasFigyelo.Data;

namespace IdojarasFigyelo
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            using (var context = new WeatherDbContext())
            {
                DbInitializer.Initialize(context);
            }

            var mainWindow = new MainWindow();
            mainWindow.Show();

            var loginWindow = new LoginWindow();
            loginWindow.Owner = mainWindow;
            loginWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            loginWindow.ShowDialog();

            if (string.IsNullOrEmpty(loginWindow.Role))
            {
                MessageBox.Show("A folytatáshoz kötelező szerepkört választani!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            mainWindow.InitializeWithRole(loginWindow.Role);
        }
    }
}