using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    public partial class MainForm : Form
    {
        private string connectionString;

        public MainForm(string connectionString)
        {
            this.connectionString = connectionString;
            InitializeComponent();
            
            // Настраиваем интерфейс в зависимости от роли пользователя
            SetupUserInterface();
            LoadTables();
        }

        /// <summary>
        /// Настраивает интерфейс в зависимости от роли пользователя
        /// </summary>
        private void SetupUserInterface()
        {
            if (!Authentication.IsAuthenticated)
            {
                MessageBox.Show("Ошибка: пользователь не авторизован!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            var user = Authentication.CurrentUser;
            
            // Обновляем заголовок с информацией о пользователе
            lblTitle.Text = $"Управление БД - {user.FullName} ({user.RoleName})";
            
            // Настраиваем видимость кнопок в зависимости от роли
            SetupButtonVisibility(user.Role);
        }

        /// <summary>
        /// Настраивает видимость кнопок в зависимости от роли пользователя
        /// </summary>
        private void SetupButtonVisibility(Authentication.UserRole role)
        {
            switch (role)
            {
                case Authentication.UserRole.Admin:
                    // Админ видит все кнопки
                    btnAdd.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    btnSalesHistory.Visible = true;
                    btnMaterialCalculator.Visible = true;
                    break;

                case Authentication.UserRole.Manager:
                    // Менеджер может управлять партнерами и просматривать историю
                    btnAdd.Visible = Authentication.HasPermission("add_partner");
                    btnEdit.Visible = Authentication.HasPermission("edit_partner");
                    btnDelete.Visible = Authentication.HasPermission("delete_partner");
                    btnSalesHistory.Visible = Authentication.HasPermission("view_sales");
                    btnMaterialCalculator.Visible = Authentication.HasPermission("view_materials_calculator");
                    break;

                case Authentication.UserRole.Supplier:
                    // Поставщик может только просматривать заказы
                    btnAdd.Visible = false;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnSalesHistory.Visible = false;
                    btnMaterialCalculator.Visible = false;
                    break;

                case Authentication.UserRole.Partner:
                    // Партнер может только просматривать свои данные
                    btnAdd.Visible = false;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnSalesHistory.Visible = Authentication.HasPermission("view_own_sales");
                    btnMaterialCalculator.Visible = false;
                    break;
            }
        }

        /// <summary>
        /// Проверяет, имеет ли текущий пользователь доступ к указанной таблице
        /// </summary>
        private bool HasTableAccess(string tableName)
        {
            if (!Authentication.IsAuthenticated) return false;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager ||
                           role == Authentication.UserRole.Partner;

                case "saleshistory":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager ||
                           role == Authentication.UserRole.Partner;

                case "products":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager ||
                           role == Authentication.UserRole.Supplier;

                case "users":
                case "roles":
                    return role == Authentication.UserRole.Admin;

                case "partnertypes":
                case "producttypes":
                case "materialtypes":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                default:
                    return role == Authentication.UserRole.Admin;
            }
        }

        private void LoadTables()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand(@"
                        SELECT TABLE_NAME 
                        FROM INFORMATION_SCHEMA.TABLES 
                        WHERE TABLE_TYPE = 'BASE TABLE' 
                        ORDER BY TABLE_NAME", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            cboTables.Items.Clear();
                            while (reader.Read())
                            {
                                string tableName = reader["TABLE_NAME"].ToString();
                                
                                // Проверяем права доступа к таблице
                                if (HasTableAccess(tableName))
                                {
                                    cboTables.Items.Add(tableName);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                string errorMessage = GetSqlErrorMessage(ex);
                MessageBox.Show($"Ошибка подключения к базе данных: {errorMessage}", "Ошибка подключения", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неожиданная ошибка при загрузке таблиц: {ex.Message}\n\n" +
                    "Проверьте:\n" +
                    "1. Правильность строки подключения\n" +
                    "2. Доступность сервера базы данных\n" +
                    "3. Права доступа к базе данных", 
                    "Критическая ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboTables_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboTables.SelectedItem != null)
            {
                LoadTableData(cboTables.SelectedItem.ToString());
            }
        }

        /// <summary>
        /// Получает отфильтрованный запрос в зависимости от роли пользователя
        /// </summary>
        private string GetFilteredQuery(string tableName)
        {
            if (!Authentication.IsAuthenticated) return $"SELECT * FROM [{tableName}]";

            var role = Authentication.CurrentUser.Role;
            var userId = Authentication.CurrentUser.UserID;

            switch (tableName.ToLower())
            {
                case "partners":
                    if (role == Authentication.UserRole.Partner)
                    {
                        // Партнер видит только свои данные
                        return "SELECT * FROM Partners WHERE PartnerID = @PartnerID";
                    }
                    break;

                case "saleshistory":
                    if (role == Authentication.UserRole.Partner)
                    {
                        // Партнер видит только свои продажи
                        return "SELECT * FROM SalesHistory WHERE PartnerID = @PartnerID";
                    }
                    break;

                case "users":
                    // Только админ может видеть пользователей
                    if (role != Authentication.UserRole.Admin)
                    {
                        return "SELECT TOP 0 * FROM Users"; // Пустой результат
                    }
                    break;

                case "roles":
                    // Только админ может видеть роли
                    if (role != Authentication.UserRole.Admin)
                    {
                        return "SELECT TOP 0 * FROM Roles"; // Пустой результат
                    }
                    break;
            }

            // По умолчанию возвращаем полный запрос
            return $"SELECT * FROM [{tableName}]";
        }

        /// <summary>
        /// Добавляет параметры к запросу в зависимости от роли пользователя
        /// </summary>
        private void AddQueryParameters(SqlDataAdapter adapter, string tableName)
        {
            if (!Authentication.IsAuthenticated) return;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                case "saleshistory":
                    if (role == Authentication.UserRole.Partner)
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@PartnerID", Authentication.CurrentUser.PartnerID);
                    }
                    break;
            }
        }

        private void LoadTableData(string tableName)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Формируем запрос в зависимости от роли пользователя
                    string query = GetFilteredQuery(tableName);
                    
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        // Добавляем параметры для фильтрации если нужно
                        AddQueryParameters(adapter, tableName);
                        
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView.DataSource = dt;
                    }
                }
                lblTableInfo.Text = $"Таблица: {tableName} | Записей: {dataGridView.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (cboTables.SelectedItem != null)
            {
                LoadTableData(cboTables.SelectedItem.ToString());
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            btnAdd_Click_Override(sender, e);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            btnEdit_Click_Override(sender, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для удаления!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboTables.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = cboTables.SelectedItem.ToString();
            
            // Проверяем права на удаление записей
            if (!HasDeletePermission(tableName))
            {
                MessageBox.Show("У вас нет прав для удаления записей в этой таблице!", "Доступ запрещен", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            DataRow selectedRow = ((DataRowView)dataGridView.SelectedRows[0].DataBoundItem).Row;
            
            // Проверяем, может ли пользователь удалить эту запись
            if (!CanEditRecord(selectedRow, tableName)) // Используем ту же логику, что и для редактирования
            {
                MessageBox.Show("У вас нет прав для удаления этой записи!", "Доступ запрещен", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (MessageBox.Show("Вы уверены, что хотите удалить выбранную запись?", "Подтверждение", 
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    DeleteRecord(tableName, selectedRow);
                    // Обновляем данные в таблице
                    LoadTableData(tableName);
                }
                catch (SqlException ex) when (ex.Number == 547)
                {
                    MessageBox.Show("Невозможно удалить запись, так как на неё есть ссылки в других таблицах. Сначала удалите или измените связанные записи.", "Удаление невозможно", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления записи: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteRecord(string tableName, DataRow row)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                // Находим первичный ключ
                string primaryKeyColumn = "";
                object primaryKeyValue = null;
                
                using (SqlCommand pkCommand = new SqlCommand($@"
                    SELECT KCU.COLUMN_NAME
                    FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS TC
                    INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS KCU
                        ON TC.CONSTRAINT_NAME = KCU.CONSTRAINT_NAME
                    WHERE TC.TABLE_NAME = @TableName AND TC.CONSTRAINT_TYPE = 'PRIMARY KEY';", connection))
                {
                    pkCommand.Parameters.AddWithValue("@TableName", tableName);
                    object pkResult = pkCommand.ExecuteScalar();
                    if (pkResult != null)
                    {
                        primaryKeyColumn = pkResult.ToString();
                        if (row.Table.Columns.Contains(primaryKeyColumn))
                        {
                            primaryKeyValue = row[primaryKeyColumn];
                        }
                    }
                }

                if (string.IsNullOrEmpty(primaryKeyColumn) || primaryKeyValue == null)
                {
                    throw new Exception("Не удалось определить первичный ключ для удаления записи");
                }

                string query = $"DELETE FROM [{tableName}] WHERE [{primaryKeyColumn}] = @pkValue";
                
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@pkValue", primaryKeyValue);
                    command.ExecuteNonQuery();
                }
            }
            
            MessageBox.Show("Запись успешно удалена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

        /// <summary>
        /// Обработчик двойного клика по строке в таблице партнеров
        /// </summary>
        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && cboTables.SelectedItem != null)
            {
                string tableName = cboTables.SelectedItem.ToString();
                
                // Если выбрана таблица партнеров, показываем историю продаж
                if (tableName.Equals("Partners", StringComparison.OrdinalIgnoreCase))
                {
                    ShowSalesHistory();
                }
                else
                {
                    // Для других таблиц - режим редактирования
                    btnEdit_Click(sender, e);
                }
            }
        }

        /// <summary>
        /// Показывает историю продаж для выбранного партнера
        /// </summary>
        private void ShowSalesHistory()
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите партнера для просмотра истории продаж!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataRow selectedRow = ((DataRowView)dataGridView.SelectedRows[0].DataBoundItem).Row;
                int partnerId = Convert.ToInt32(selectedRow["PartnerID"]);
                string partnerName = selectedRow["PartnerName"].ToString();

                SalesHistoryForm salesHistoryForm = new SalesHistoryForm(connectionString, partnerId, partnerName);
                salesHistoryForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия истории продаж: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "История продаж"
        /// </summary>
        private void btnSalesHistory_Click(object sender, EventArgs e)
        {
            if (cboTables.SelectedItem == null || !cboTables.SelectedItem.ToString().Equals("Partners", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Для просмотра истории продаж выберите таблицу 'Partners'!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ShowSalesHistory();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Калькулятор материалов"
        /// </summary>
        private void btnMaterialCalculator_Click(object sender, EventArgs e)
        {
            MaterialCalculatorForm calculatorForm = new MaterialCalculatorForm();
            calculatorForm.ShowDialog();
        }

        /// <summary>
        /// Проверяет, имеет ли текущий пользователь права на добавление записей в указанную таблицу
        /// </summary>
        private bool HasAddPermission(string tableName)
        {
            if (!Authentication.IsAuthenticated) return false;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "saleshistory":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "users":
                case "roles":
                    return role == Authentication.UserRole.Admin;

                case "partnertypes":
                case "producttypes":
                case "materialtypes":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                default:
                    return role == Authentication.UserRole.Admin;
            }
        }

        /// <summary>
        /// Переопределенный метод для обработки добавления партнера
        /// </summary>
        private void btnAdd_Click_Override(object sender, EventArgs e)
        {
            if (cboTables.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу для добавления записи!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = cboTables.SelectedItem.ToString();
            
            // Проверяем права на добавление записей
            if (!HasAddPermission(tableName))
            {
                MessageBox.Show("У вас нет прав для добавления записей в эту таблицу!", "Доступ запрещен", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Если это таблица партнеров, используем специализированную форму
            if (tableName.Equals("Partners", StringComparison.OrdinalIgnoreCase))
            {
                PartnerForm partnerForm = new PartnerForm(connectionString);
                if (partnerForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTableData(tableName);
                }
            }
            else
            {
                // Для других таблиц используем стандартную форму
                RecordForm recordForm = new RecordForm(connectionString, tableName);
                if (recordForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTableData(tableName);
                }
            }
        }

        /// <summary>
        /// Проверяет, имеет ли текущий пользователь права на редактирование записей в указанной таблице
        /// </summary>
        private bool HasEditPermission(string tableName)
        {
            if (!Authentication.IsAuthenticated) return false;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "saleshistory":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "users":
                case "roles":
                    return role == Authentication.UserRole.Admin;

                case "partnertypes":
                case "producttypes":
                case "materialtypes":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                default:
                    return role == Authentication.UserRole.Admin;
            }
        }

        /// <summary>
        /// Проверяет, может ли текущий пользователь редактировать конкретную запись
        /// </summary>
        private bool CanEditRecord(DataRow row, string tableName)
        {
            if (!Authentication.IsAuthenticated) return false;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                    if (role == Authentication.UserRole.Partner)
                    {
                        // Партнер может редактировать только свои данные
                        int partnerId = Convert.ToInt32(row["PartnerID"]);
                        return partnerId == Authentication.CurrentUser.PartnerID;
                    }
                    break;

                case "saleshistory":
                    if (role == Authentication.UserRole.Partner)
                    {
                        // Партнер может редактировать только свои продажи
                        int partnerId = Convert.ToInt32(row["PartnerID"]);
                        return partnerId == Authentication.CurrentUser.PartnerID;
                    }
                    break;
            }

            // Для других случаев используем общие права на редактирование
            return HasEditPermission(tableName);
        }

        /// <summary>
        /// Переопределенный метод для обработки редактирования партнера
        /// </summary>
        private void btnEdit_Click_Override(object sender, EventArgs e)
        {
            if (dataGridView.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите строку для редактирования!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboTables.SelectedItem == null)
            {
                MessageBox.Show("Выберите таблицу!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tableName = cboTables.SelectedItem.ToString();
            
            // Проверяем права на редактирование записей
            if (!HasEditPermission(tableName))
            {
                MessageBox.Show("У вас нет прав для редактирования записей в этой таблице!", "Доступ запрещен", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            DataRow selectedRow = ((DataRowView)dataGridView.SelectedRows[0].DataBoundItem).Row;
            
            // Проверяем, может ли пользователь редактировать эту запись
            if (!CanEditRecord(selectedRow, tableName))
            {
                MessageBox.Show("У вас нет прав для редактирования этой записи!", "Доступ запрещен", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            // Если это таблица партнеров, используем специализированную форму
            if (tableName.Equals("Partners", StringComparison.OrdinalIgnoreCase))
            {
                PartnerForm partnerForm = new PartnerForm(connectionString, selectedRow);
                if (partnerForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTableData(tableName);
                }
            }
            else
            {
                // Для других таблиц используем стандартную форму
                RecordForm recordForm = new RecordForm(connectionString, tableName, selectedRow);
                if (recordForm.ShowDialog() == DialogResult.OK)
                {
                    LoadTableData(tableName);
                }
            }
        }

        /// <summary>
        /// Проверяет, имеет ли текущий пользователь права на удаление записей в указанной таблице
        /// </summary>
        private bool HasDeletePermission(string tableName)
        {
            if (!Authentication.IsAuthenticated) return false;

            var role = Authentication.CurrentUser.Role;

            switch (tableName.ToLower())
            {
                case "partners":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "saleshistory":
                    return role == Authentication.UserRole.Admin || 
                           role == Authentication.UserRole.Manager;

                case "users":
                case "roles":
                    return role == Authentication.UserRole.Admin;

                case "partnertypes":
                case "producttypes":
                case "materialtypes":
                    return role == Authentication.UserRole.Admin;

                default:
                    return role == Authentication.UserRole.Admin;
            }
        }

        /// <summary>
        /// Получает понятное сообщение об ошибке SQL Server
        /// </summary>
        /// <param name="ex">Исключение SQL Server</param>
        /// <returns>Понятное сообщение об ошибке</returns>
        private string GetSqlErrorMessage(SqlException ex)
        {
            switch (ex.Number)
            {
                case 2:
                    return "Сервер базы данных недоступен. Проверьте подключение к сети и настройки сервера.";
                case 53:
                    return "Не удалось подключиться к серверу базы данных. Проверьте имя сервера и порт.";
                case 18456:
                    return "Ошибка входа в систему. Проверьте имя пользователя и пароль.";
                case 4060:
                    return "Указанная база данных не существует.";
                case 229:
                    return "Недостаточно прав для выполнения операции.";
                case 547:
                    return "Нарушение ссылочной целостности. Удалите связанные записи.";
                case 2627:
                    return "Нарушение уникальности. Запись с такими данными уже существует.";
                case 515:
                    return "Не удалось вставить значение NULL в обязательное поле.";
                default:
                    return $"Код ошибки {ex.Number}: {ex.Message}";
            }
        }
    }
} 