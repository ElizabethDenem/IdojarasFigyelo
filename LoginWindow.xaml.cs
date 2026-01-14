using System.Windows;

namespace IdojarasFigyelo
{
    public partial class LoginWindow : Window
    {
        public string Role { get; private set; } = null;

        public LoginWindow()
        {
            InitializeComponent();
        }

        private void User_Click(object sender, RoutedEventArgs e)
        {
            Role = "User";
            DialogResult = true;
        }

        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            Role = "Admin";
            DialogResult = true;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            base.OnClosing(e);

            // Ha még nem választott szerepkört és nem programozott lezárás
            if (Role == null && !DialogResult.HasValue)
            {
                e.Cancel = true; // ne zárja be az ablakot
                MessageBox.Show("Kérlek válassz szerepkört a folytatáshoz.", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }

    //public partial class LoginWindow : Window
    //{
    //    public string Role { get; private set; }

    //    public LoginWindow()
    //    {
    //        InitializeComponent();
    //    }

    //    private void User_Click(object sender, RoutedEventArgs e)
    //    {
    //        Role = "User";
    //        DialogResult = true;
    //    }

    //    private void Admin_Click(object sender, RoutedEventArgs e)
    //    {
    //        Role = "Admin";
    //        DialogResult = true;
    //    }
    //}
}
