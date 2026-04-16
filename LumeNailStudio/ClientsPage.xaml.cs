using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;  // ← ИЗМЕНЕНО: используем Microsoft.Data.SqlClient

namespace LumeNailStudio
{
    public partial class ClientsPage : Page
    {
        public ClientsPage()
        {
            InitializeComponent();
            DatePicker.SelectedDate = DateTime.Today;
            LoadRecentRecords();
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtName.Text))
            {
                MessageBox.Show("Введите имя клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(TxtPhone.Text))
            {
                MessageBox.Show("Введите телефон клиента!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string service = (CmbService.SelectedItem as ComboBoxItem)?.Content.ToString();
            string date = DatePicker.SelectedDate?.ToString("yyyy-MM-dd");
            string time = (CmbTime.SelectedItem as ComboBoxItem)?.Content.ToString();

            try
            {
                // Используем Microsoft.Data.SqlClient.SqlParameter
                string query = "EXEC sp_AddAppointment @ClientName, @ClientPhone, @ServiceName, @Date, @Time";

                var parameters = new SqlParameter[]  // ← ИЗМЕНЕНО: убрали полное имя
                {
                    new SqlParameter("@ClientName", TxtName.Text),
                    new SqlParameter("@ClientPhone", TxtPhone.Text),
                    new SqlParameter("@ServiceName", service),
                    new SqlParameter("@Date", date),
                    new SqlParameter("@Time", time)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);

                MessageBox.Show("Запись успешно сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                TxtName.Clear();
                TxtPhone.Clear();
                CmbService.SelectedIndex = 0;
                CmbTime.SelectedIndex = 0;

                LoadRecentRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadRecentRecords()
        {
            try
            {
                string query = @"SELECT TOP 5 c.FullName, c.Phone, a.AppointmentDate, a.AppointmentTime 
                                FROM Appointments a 
                                INNER JOIN Clients c ON a.ClientID = c.ClientID 
                                ORDER BY a.AppointmentDate DESC";

                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                ListRecords.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string record = $"{row["FullName"]} | {row["Phone"]} | {Convert.ToDateTime(row["AppointmentDate"]):dd.MM.yyyy} | {row["AppointmentTime"]}";
                    ListRecords.Items.Add(record);
                }
            }
            catch (Exception ex)
            {
                ListRecords.Items.Add("Ошибка загрузки данных: " + ex.Message);
            }
        }
    }
}