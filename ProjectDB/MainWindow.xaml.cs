using System;
using System.Windows;
using System.Windows.Input;

namespace ProjectDB
{
    public partial class MainWindow : Window
    {
        private DBConnection DBConnect;

        public MainWindow()
        {
            InitializeComponent();
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

            UsernameTextBox.Text = "";
            passwordBox1.Password = "";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            string username = UsernameTextBox.Text;
            string password = passwordBox1.Password;

            try
            {
                if (username == "postgres")
                {
                    DBConnect = new DBConnection("localhost", 5432, username, password, "ProjectDB");
                    DBConnect.OpenConnection();
                    var DBWin = new DBWindow(DBConnect);
                    DBWin.Show();
                    Mouse.OverrideCursor = null;
                    Close();
                }
                else
                {
                    DBConnect = new DBConnection("localhost", 5432, username, password, "ProjectDB");
                    DBConnect.OpenConnection();
                    var DBWin2 = new DBWindow2(DBConnect);
                    DBWin2.Show();
                    Mouse.OverrideCursor = null;
                    Close();
                }
            }
            catch (Exception ex)
            {
                Mouse.OverrideCursor = null;
                MessageBox.Show($"Помилка підключення до бази даних: {ex.Message}");
            }
        }
    }
}
