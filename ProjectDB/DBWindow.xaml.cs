using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Reporting.WinForms;
using Npgsql;

namespace ProjectDB
{
    public partial class DBWindow : Window
    {
        private DBConnection DBConnect;

        public DBWindow(DBConnection DBConnect)
        {
            InitializeComponent();
            this.DBConnect = DBConnect;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mWindow = new MainWindow();
            mWindow.Show();

            this.Close();
        }

        private void ShowButtons_Click(object sender, RoutedEventArgs e)
        {
            report.Opacity = 0.5;
            table.Opacity = 1;

            ReportsPanel.Visibility = Visibility.Collapsed;
            TablesPanel.Visibility = Visibility.Visible;

            dataGrid.Visibility = Visibility.Visible;
            R1.Visibility = Visibility.Collapsed;
            R2.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Collapsed;

            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;
        }

        private void ShowButtons2_Click(object sender, RoutedEventArgs e)
        {
            table.Opacity = 0.5;
            report.Opacity = 1;

            TablesPanel.Visibility = Visibility.Collapsed;
            ReportsPanel.Visibility = Visibility.Visible;

            dataGrid.Visibility = Visibility.Collapsed;
            R1.Visibility = Visibility.Visible;
        }

        private async void ShowTable_Click(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer1.Clear();
            MyReportViewer2.Clear();

            R4.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R2.Visibility = Visibility.Collapsed;
            R1.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;
            dataGrid.ItemsSource = null;

            System.Windows.Controls.Button button = sender as System.Windows.Controls.Button;

            string tableName = button.Tag.ToString();

            if (tableName == "Results_View")
            {
                loadingLabel.Visibility = Visibility.Visible;
                await Task.Delay(100);

                try
                {
                    string query = $"SELECT * FROM {tableName}";
                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(query, DBConnect.GetConnection());
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dataGrid.ItemsSource = dataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show($"Помилка: {ex.Message}");
                }

                loadingLabel.Visibility = Visibility.Collapsed;
            }
            else
            {
                try
                {
                    string query = $"SELECT * FROM {tableName}";
                    NpgsqlDataAdapter dataAdapter = new NpgsqlDataAdapter(query, DBConnect.GetConnection());
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);

                    dataGrid.ItemsSource = dataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show($"Помилка: {ex.Message}");
                }
            }

            Mouse.OverrideCursor = null;
        }

        private async void Button_Report_1(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer1.Clear();

            R1.Visibility = Visibility.Visible;
            R2.Visibility= Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;

            await Task.Delay(100);

            DataSet MyDataSet = new DataSet();
            string sSql = "select * from Connected_Stations";
            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, DBConnect.GetConnection()))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer1.ProcessingMode = ProcessingMode.Local;
            MyReportViewer1.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report1.rdlc";
            MyReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet1", MyDataSet.Tables[0]));
            MyReportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer1.RefreshReport();

            Mouse.OverrideCursor = null;
        }

        private void Button_Report_2(object sender, RoutedEventArgs e)
        {
            MyReportViewer2.Clear();

            R1.Visibility = Visibility.Collapsed;
            R2.Visibility = Visibility.Visible;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Visible;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;

            string query = "SELECT DISTINCT Name_ FROM Station;";
            NpgsqlCommand command = new NpgsqlCommand(query, DBConnect.GetConnection());
            NpgsqlDataReader reader = command.ExecuteReader();

            d_Station.Items.Clear();

            while (reader.Read())
            {
                string id = reader["Name_"].ToString();
                d_Station.Items.Add(id);
            }

            reader.Close();
        }

        private void Button_Data_1(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer2.Clear();
            string conn = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=ProjectDB;";
            DateTime fromDate;
            DateTime toDate;
            string address;

            NpgsqlConnection connection = new NpgsqlConnection(conn);
            connection.Open();

            using (NpgsqlCommand stationCommand = new NpgsqlCommand($"SELECT ID_Station FROM Station WHERE Name_ = '{d_Station.Text}'", connection))
            {
                address = stationCommand.ExecuteScalar() as string;
            }

            fromDate = d_date1.SelectedDate ?? DateTime.MinValue;
            toDate = d_date2.SelectedDate ?? DateTime.MaxValue;
            DataSet MyDataSet = new DataSet();
            MyDataSet.Clear();

            string sSql = $"SELECT\r\n    M.Title AS Parameter_Name_,\r\n\tM.Unit AS Parameter_Unit,\r\n    ROUND(MAX(R.Value_)::numeric, 2) AS Max_Value,\r\n    ROUND(MIN(R.Value_)::numeric, 2) AS Min_Value,\r\n    ROUND(AVG(R.Value_)::numeric, 2) AS Avg_Value\r\nFROM\r\n    Measured_Unit AS M\r\nJOIN\r\n    Results AS R ON M.ID_Measured_Unit = R.ID_Measured_Unit\r\nWHERE\r\n\tR.ID_Station = '{address}'\r\n\tAND R.Time_ >= '{fromDate}'\r\n\tAND R.Time_ <= '{toDate}'\r\nGROUP BY\r\n    M.Title,\r\n\tM.Unit;";

            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, connection))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer2.ProcessingMode = ProcessingMode.Local;
            MyReportViewer2.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report2.rdlc";

            MyReportViewer2.LocalReport.SetParameters(new ReportParameter("ParameterName", d_Station.Text));
            MyReportViewer2.LocalReport.SetParameters(new ReportParameter("ParameterFromDate", fromDate.ToString("dd-MM-yyyy")));
            MyReportViewer2.LocalReport.SetParameters(new ReportParameter("ParameterToDate", toDate.ToString("dd-MM-yyyy")));

            MyReportViewer2.LocalReport.DataSources.Add(new ReportDataSource("DataSet2", MyDataSet.Tables[0]));
            MyReportViewer2.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer2.RefreshReport();

            connection.Close();

            Mouse.OverrideCursor = null;
        }

        private void Button_Report_3(object sender, RoutedEventArgs e)
        {
            MyReportViewer3.Clear();

            R1.Visibility = Visibility.Collapsed;
            R2.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Visible;
            R4.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Visible;
            ReportInput3.Visibility = Visibility.Collapsed;
        }

        private void Button_Data_2(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer3.Clear();
            string conn = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=ProjectDB;";
            DateTime fromDate;
            DateTime toDate;

            NpgsqlConnection connection = new NpgsqlConnection(conn);
            connection.Open();

            fromDate = d_date11.SelectedDate ?? DateTime.MinValue;
            toDate = d_date22.SelectedDate ?? DateTime.MaxValue;
            DataSet MyDataSet = new DataSet();
            MyDataSet.Clear();

            string sSql = $"SELECT\r\n    S.City AS City,\r\n    MU.Title AS Parameter_,\r\n    MAX(R.Value_) AS Max_Value\r\nFROM Results R\r\nINNER JOIN Measured_Unit MU ON R.ID_Measured_Unit = MU.ID_Measured_Unit\r\nINNER JOIN Station S ON R.ID_Station = S.ID_Station\r\nWHERE R.Time_ BETWEEN '{fromDate}' AND '{toDate}'\r\n      AND (MU.Title = 'PM2.5' OR MU.Title = 'PM10')\r\nGROUP BY S.City, MU.Title;";

            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, connection))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer3.ProcessingMode = ProcessingMode.Local;
            MyReportViewer3.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report3.rdlc";

            MyReportViewer3.LocalReport.SetParameters(new ReportParameter("FromDate", fromDate.ToString("dd-MM-yyyy")));
            MyReportViewer3.LocalReport.SetParameters(new ReportParameter("ToDate", toDate.ToString("dd-MM-yyyy")));

            MyReportViewer3.LocalReport.DataSources.Add(new ReportDataSource("DataSet7", MyDataSet.Tables[0]));
            MyReportViewer3.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer3.RefreshReport();
            connection.Close();

            Mouse.OverrideCursor = null;
        }

        private void Button_Report_4(object sender, RoutedEventArgs e)
        {
            MyReportViewer4.Clear();

            R1.Visibility = Visibility.Collapsed;
            R2.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Visible;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Visible;

            string query = "SELECT DISTINCT Name_ FROM Station;";
            NpgsqlCommand command = new NpgsqlCommand(query, DBConnect.GetConnection());
            NpgsqlDataReader reader = command.ExecuteReader();

            d_Station2.Items.Clear();

            while (reader.Read())
            {
                string id = reader["Name_"].ToString();
                d_Station2.Items.Add(id);
            }

            reader.Close();
        }

        private void Button_Data_3(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer4.Clear();
            string conn = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=ProjectDB;";

            NpgsqlConnection connection = new NpgsqlConnection(conn);
            connection.Open();

            DataSet MyDataSet = new DataSet();
            MyDataSet.Clear();

            string dateQuery = "SELECT MIN(Time_) AS MinDate, MAX(Time_) AS MaxDate FROM Results";
            NpgsqlCommand dateCommand = new NpgsqlCommand(dateQuery, connection);
            NpgsqlDataReader dateReader = dateCommand.ExecuteReader();

            DateTime minDate = DateTime.MinValue;
            DateTime maxDate = DateTime.MaxValue;

            if (dateReader.Read())
            {
                minDate = dateReader.IsDBNull(0) ? DateTime.MinValue : dateReader.GetDateTime(0);
                maxDate = dateReader.IsDBNull(1) ? DateTime.MaxValue : dateReader.GetDateTime(1);
            }

            string minDateString = minDate.ToString("dd-MM-yyyy HH:mm:ss");
            string maxDateString = maxDate.ToString("dd-MM-yyyy HH:mm:ss");

            dateReader.Close();

            string sSql = $"SELECT\r\n    s.Name_ AS \"Назва станції\",\r\n    c.Designation AS Категорія,\r\n    COUNT(*) AS Кількість\r\nFROM Results r\r\nJOIN Optimal_Value o ON r.ID_Measured_Unit = o.ID_Measured_Unit\r\nJOIN category c ON o.ID_Category = c.ID_Category\r\nJOIN Station s ON r.ID_Station = s.ID_Station\r\nWHERE r.ID_Measured_Unit = '3'\r\n    AND Value_ >= o.Bottom_Border\r\n    AND (Value_ < o.Upper_Border OR o.Upper_Border IS NULL)\r\n    AND c.Designation NOT IN ('Excellent', 'Fine', 'Moderate')\r\n\tAND s.Name_ = '{d_Station2.Text}'\r\nGROUP BY s.Name_, c.Designation;";

            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, connection))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer4.ProcessingMode = ProcessingMode.Local;
            MyReportViewer4.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report4.rdlc";

            MyReportViewer4.LocalReport.SetParameters(new ReportParameter("ParameterName", d_Station2.Text));
            MyReportViewer4.LocalReport.SetParameters(new ReportParameter("minDateString", minDateString));
            MyReportViewer4.LocalReport.SetParameters(new ReportParameter("maxDateString", maxDateString));

            MyReportViewer4.LocalReport.DataSources.Add(new ReportDataSource("DataSet4", MyDataSet.Tables[0]));
            MyReportViewer4.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer4.RefreshReport();
            connection.Close();

            Mouse.OverrideCursor = null;
        }

        private async void Button_Report_5(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer1.Clear();

            R1.Visibility = Visibility.Visible;
            R2.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;

            await Task.Delay(100);

            DataSet MyDataSet = new DataSet();
            string sSql = "select * from Sulfur_dioxide_Count";
            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, DBConnect.GetConnection()))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer1.ProcessingMode = ProcessingMode.Local;
            MyReportViewer1.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report5.rdlc";
            MyReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet5", MyDataSet.Tables[0]));
            MyReportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer1.RefreshReport();

            Mouse.OverrideCursor = null;
        }

        private async void Button_Report_6(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Wait;

            MyReportViewer1.Clear();

            R1.Visibility = Visibility.Visible;
            R2.Visibility = Visibility.Collapsed;
            R3.Visibility = Visibility.Collapsed;
            R4.Visibility = Visibility.Collapsed;
            ReportInput.Visibility = Visibility.Collapsed;
            ReportInput2.Visibility = Visibility.Collapsed;
            ReportInput3.Visibility = Visibility.Collapsed;

            await Task.Delay(100);

            DataSet MyDataSet = new DataSet();
            string sSql = "select * from Carbon_monoxide_Count";
            using (NpgsqlCommand npgsqlcmd = new NpgsqlCommand(sSql, DBConnect.GetConnection()))
            {
                try
                {
                    NpgsqlDataAdapter da = new NpgsqlDataAdapter(npgsqlcmd);
                    da.Fill(MyDataSet);
                }
                catch (Exception exMessage)
                {
                    System.Windows.Forms.MessageBox.Show(exMessage.Message);
                }
            }

            MyReportViewer1.ProcessingMode = ProcessingMode.Local;
            MyReportViewer1.LocalReport.ReportPath = @"D:\University\3rd year\DB\ProjectDB\ProjectDB\Report6.rdlc";
            MyReportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSet6", MyDataSet.Tables[0]));
            MyReportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
            MyReportViewer1.RefreshReport();

            Mouse.OverrideCursor = null;
        }
    }
}