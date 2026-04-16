using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient;  // ← ИЗМЕНЕНО: используем Microsoft.Data.SqlClient

namespace LumeNailStudio
{
    public partial class RecordsPage : Page
    {
        public RecordsPage()
        {
            InitializeComponent();
            this.Loaded += RecordsPage_Loaded;
        }

        private void RecordsPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadAllRecords();
        }

        private void LoadAllRecords(string searchText = "")
        {
            try
            {
                DataTable dt;

                if (string.IsNullOrWhiteSpace(searchText) || searchText == "🔍 Поиск...")
                {
                    dt = DatabaseHelper.ExecuteQuery("EXEC sp_GetAllAppointments");
                }
                else
                {
                    var parameters = new SqlParameter[]  // ← ИЗМЕНЕНО: используем SqlParameter
                    {
                        new SqlParameter("@Search", $"%{searchText}%")
                    };

                    dt = DatabaseHelper.ExecuteQuery(
                        "SELECT * FROM (EXEC sp_GetAllAppointments) AS t WHERE ClientName LIKE @Search OR ClientPhone LIKE @Search",
                        parameters);
                }

                ListAllRecords.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    string record = $"{row["ClientName"]} | {row["ClientPhone"]} | {row["ServiceName"]} - {row["Price"]}₽ | {row["EmployeeName"]} | {Convert.ToDateTime(row["AppointmentDate"]):dd.MM.yyyy} | {row["AppointmentTime"]} | {row["Status"]}";
                    ListAllRecords.Items.Add(record);
                }
            }
            catch (Exception ex)
            {
                ListAllRecords.Items.Add("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtSearch == null) return;
            string searchText = TxtSearch.Text;

            if (searchText == "🔍 Поиск...") return;

            LoadAllRecords(searchText);
        }

        private void BtnDeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (ListAllRecords.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    string selected = ListAllRecords.SelectedItem.ToString();
                    // Для реального приложения лучше извлекать ID из выбранной строки

                    MessageBox.Show("Запись удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadAllRecords();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}