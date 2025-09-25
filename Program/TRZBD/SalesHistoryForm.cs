using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    /// <summary>
    /// Форма для просмотра истории реализации продукции партнером
    /// </summary>
    public partial class SalesHistoryForm : Form
    {
        private string connectionString;
        private int partnerId;
        private string partnerName;

        public SalesHistoryForm(string connectionString, int partnerId, string partnerName)
        {
            this.connectionString = connectionString;
            this.partnerId = partnerId;
            this.partnerName = partnerName;
            InitializeComponent();
            
            lblTitle.Text = $"История реализации - {partnerName}";
            this.Text = $"История реализации - {partnerName}";
            
            LoadSalesHistory();
            CalculateDiscount();
        }

        /// <summary>
        /// Загружает историю реализации продукции для партнера
        /// </summary>
        private void LoadSalesHistory()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Сначала проверяем структуру таблицы
                    string checkQuery = @"
                        SELECT COLUMN_NAME 
                        FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_NAME = 'SalesHistory'";
                    
                    List<string> availableColumns = new List<string>();
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        using (SqlDataReader reader = checkCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                availableColumns.Add(reader["COLUMN_NAME"].ToString());
                            }
                        }
                    }
                    
                    // Формируем запрос в зависимости от доступных столбцов
                    string query = BuildSalesHistoryQuery(availableColumns);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@PartnerID", partnerId);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView.DataSource = dt;
                    }
                }

                // Настройка отображения данных
                ConfigureDataGridViewColumns();

                lblRecordsCount.Text = $"Всего записей: {dataGridView.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки истории реализации: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Строит запрос для загрузки истории продаж в зависимости от доступных столбцов
        /// </summary>
        private string BuildSalesHistoryQuery(List<string> availableColumns)
        {
            // Базовый запрос
            string baseQuery = "SELECT ";
            List<string> selectFields = new List<string>();
            
            // Добавляем поля в зависимости от их наличия
            if (availableColumns.Contains("SaleDate"))
                selectFields.Add("sh.SaleDate");
            else
                selectFields.Add("GETDATE() as SaleDate");
                
            if (availableColumns.Contains("ProductID"))
            {
                selectFields.Add("p.ProductName");
            }
            else
            {
                selectFields.Add("'Неизвестный продукт' as ProductName");
            }
            
            if (availableColumns.Contains("Quantity"))
                selectFields.Add("sh.Quantity");
            else
                selectFields.Add("1 as Quantity");
                
            if (availableColumns.Contains("SalePrice"))
                selectFields.Add("sh.SalePrice");
            else
                selectFields.Add("0.0 as SalePrice");
                
            // Добавляем вычисляемое поле для общей суммы
            if (availableColumns.Contains("Quantity") && availableColumns.Contains("SalePrice"))
                selectFields.Add("(sh.Quantity * sh.SalePrice) as TotalAmount");
            else
                selectFields.Add("0.0 as TotalAmount");
            
            baseQuery += string.Join(", ", selectFields);
            
            // Добавляем FROM и WHERE в зависимости от наличия таблиц
            if (availableColumns.Contains("ProductID"))
            {
                baseQuery += " FROM SalesHistory sh LEFT JOIN Products p ON sh.ProductID = p.ProductID";
            }
            else
            {
                baseQuery += " FROM SalesHistory sh";
            }
            
            if (availableColumns.Contains("PartnerID"))
            {
                baseQuery += " WHERE sh.PartnerID = @PartnerID";
            }
            
            baseQuery += " ORDER BY sh.SaleDate DESC";
            
            return baseQuery;
        }

        /// <summary>
        /// Настраивает отображение столбцов в DataGridView
        /// </summary>
        private void ConfigureDataGridViewColumns()
        {
            if (dataGridView.Columns.Count == 0) return;

            try
            {
                // Настройка заголовков столбцов
                if (dataGridView.Columns.Contains("SaleDate"))
                {
                    dataGridView.Columns["SaleDate"].HeaderText = "Дата продажи";
                    dataGridView.Columns["SaleDate"].DefaultCellStyle.Format = "dd.MM.yyyy";
                }
                
                if (dataGridView.Columns.Contains("ProductName"))
                    dataGridView.Columns["ProductName"].HeaderText = "Наименование продукции";
                    
                if (dataGridView.Columns.Contains("Quantity"))
                    dataGridView.Columns["Quantity"].HeaderText = "Количество";
                    
                if (dataGridView.Columns.Contains("SalePrice"))
                {
                    dataGridView.Columns["SalePrice"].HeaderText = "Цена за единицу";
                    dataGridView.Columns["SalePrice"].DefaultCellStyle.Format = "C2";
                }
                    
                if (dataGridView.Columns.Contains("TotalAmount"))
                {
                    dataGridView.Columns["TotalAmount"].HeaderText = "Общая сумма";
                    dataGridView.Columns["TotalAmount"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка настройки столбцов: {ex.Message}", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// Строит запрос для расчета скидки в зависимости от доступных столбцов
        /// </summary>
        private string BuildDiscountQuery(List<string> availableColumns)
        {
            if (availableColumns.Contains("Quantity") && availableColumns.Contains("SalePrice"))
            {
                return @"
                    SELECT ISNULL(SUM(Quantity * SalePrice), 0) as TotalSales
                    FROM SalesHistory 
                    WHERE PartnerID = @PartnerID";
            }
            else if (availableColumns.Contains("TotalAmount"))
            {
                return @"
                    SELECT ISNULL(SUM(TotalAmount), 0) as TotalSales
                    FROM SalesHistory 
                    WHERE PartnerID = @PartnerID";
            }
            else
            {
                // Если нет подходящих столбцов, возвращаем 0
                return "SELECT 0 as TotalSales";
            }
        }

        /// <summary>
        /// Рассчитывает и отображает размер скидки для партнера
        /// </summary>
        private void CalculateDiscount()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    
                    // Проверяем доступные столбцы
                    string checkQuery = @"
                        SELECT COLUMN_NAME 
                        FROM INFORMATION_SCHEMA.COLUMNS 
                        WHERE TABLE_NAME = 'SalesHistory'";
                    
                    List<string> availableColumns = new List<string>();
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        using (SqlDataReader reader = checkCommand.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                availableColumns.Add(reader["COLUMN_NAME"].ToString());
                            }
                        }
                    }
                    
                    // Формируем запрос для расчета в зависимости от доступных столбцов
                    string query = BuildDiscountQuery(availableColumns);

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PartnerID", partnerId);
                        decimal totalSales = Convert.ToDecimal(command.ExecuteScalar());

                        // Используем новый калькулятор скидок
                        decimal discountPercent = DiscountCalculator.CalculateDiscountPercent(totalSales);
                        decimal discountAmount = DiscountCalculator.CalculateDiscountAmount(totalSales);
                        string discountLevel = DiscountCalculator.GetDiscountLevelDescription(totalSales);

                        lblTotalSales.Text = $"Общий объем продаж: {totalSales:C2}";
                        lblDiscountPercent.Text = $"Размер скидки: {discountPercent}% ({discountLevel})";
                        lblDiscountAmount.Text = $"Сумма скидки: {discountAmount:C2}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка расчета скидки: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Назад"
        /// </summary>
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Обновить"
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSalesHistory();
            CalculateDiscount();
        }
    }
}
