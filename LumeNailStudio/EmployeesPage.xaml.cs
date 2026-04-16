using System.Data;
using System.Windows.Controls;

namespace LumeNailStudio
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery("EXEC sp_GetAllEmployees");
                // Данные загружаются, но для простоты оставляем статический дизайн
                // При желании можно динамически создавать карточки сотрудников
            }
            catch
            {
                // Если БД не подключена, используем статические данные из XAML
            }
        }
    }
}