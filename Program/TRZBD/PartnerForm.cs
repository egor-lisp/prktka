using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    /// <summary>
    /// Форма для добавления и редактирования данных партнера
    /// </summary>
    public partial class PartnerForm : Form
    {
        private string connectionString;
        private DataRow currentPartnerRow;
        private bool isEditMode;

        public PartnerForm(string connectionString, DataRow partnerRow = null)
        {
            this.connectionString = connectionString;
            this.currentPartnerRow = partnerRow;
            this.isEditMode = partnerRow != null;
            InitializeComponent();
            
            LoadPartnerTypes();
            
            if (isEditMode)
            {
                LoadCurrentPartnerData();
                lblTitle.Text = "Редактировать партнера";
                this.Text = "Редактирование партнера";
            }
            else
            {
                lblTitle.Text = "Добавить партнера";
                this.Text = "Добавление партнера";
            }
        }

        /// <summary>
        /// Загружает типы партнеров в выпадающий список
        /// </summary>
        private void LoadPartnerTypes()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand command = new SqlCommand("SELECT PartnerTypeID, TypeName FROM PartnerTypes ORDER BY TypeName", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            cboPartnerType.Items.Clear();
                            while (reader.Read())
                            {
                                // Создаем объект с ID и названием для выпадающего списка
                                var item = new { ID = reader["PartnerTypeID"], Name = reader["TypeName"].ToString() };
                                cboPartnerType.Items.Add(item);
                                cboPartnerType.DisplayMember = "Name";
                                cboPartnerType.ValueMember = "ID";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Если не удалось загрузить из базы, используем стандартные типы
                MessageBox.Show($"Не удалось загрузить типы партнеров из базы данных: {ex.Message}\n" +
                    "Будут использованы стандартные типы.", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
                LoadDefaultPartnerTypes();
            }
        }

        /// <summary>
        /// Загружает стандартные типы партнеров если база данных недоступна
        /// </summary>
        private void LoadDefaultPartnerTypes()
        {
            cboPartnerType.Items.Clear();
            cboPartnerType.Items.AddRange(new string[] {
                "Розничный магазин",
                "Оптовый поставщик", 
                "Интернет-магазин",
                "Дистрибьютор",
                "Сервисная компания"
            });
            
            if (cboPartnerType.Items.Count > 0)
                cboPartnerType.SelectedIndex = 0;
        }

        /// <summary>
        /// Загружает данные текущего партнера для редактирования
        /// </summary>
        private void LoadCurrentPartnerData()
        {
            if (currentPartnerRow == null) return;

            try
            {
                txtPartnerName.Text = currentPartnerRow["PartnerName"]?.ToString() ?? "";
                
                // Загружаем тип партнера по ID
                if (currentPartnerRow["PartnerTypeID"] != DBNull.Value)
                {
                    int partnerTypeId = Convert.ToInt32(currentPartnerRow["PartnerTypeID"]);
                    // Находим соответствующий элемент в выпадающем списке
                    foreach (var item in cboPartnerType.Items)
                    {
                        var typeItem = (dynamic)item;
                        if (typeItem.ID == partnerTypeId)
                        {
                            cboPartnerType.SelectedItem = item;
                            break;
                        }
                    }
                }
                
                nudRating.Value = Convert.ToDecimal(currentPartnerRow["Rating"] ?? 0);
                txtAddress.Text = currentPartnerRow["LegalAddress"]?.ToString() ?? "";
                txtDirectorName.Text = currentPartnerRow["DirectorName"]?.ToString() ?? "";
                txtPhone.Text = currentPartnerRow["Phone"]?.ToString() ?? "";
                txtEmail.Text = currentPartnerRow["Email"]?.ToString() ?? "";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных партнера: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Сохранить"
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Валидация данных
            if (!ValidateInput())
                return;

            try
            {
                if (isEditMode)
                {
                    UpdatePartner();
                }
                else
                {
                    InsertPartner();
                }
                
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения партнера: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Валидация введенных данных
        /// </summary>
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtPartnerName.Text))
            {
                MessageBox.Show("Пожалуйста, введите наименование партнера!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPartnerName.Focus();
                return false;
            }

            if (cboPartnerType.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите тип партнера!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboPartnerType.Focus();
                return false;
            }

            if (nudRating.Value < 0)
            {
                MessageBox.Show("Рейтинг должен быть неотрицательным числом!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nudRating.Focus();
                return false;
            }

            if (!string.IsNullOrWhiteSpace(txtEmail.Text) && !IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Пожалуйста, введите корректный email адрес!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return false;
            }

            return true;
        }

        /// <summary>
        /// Проверка корректности email адреса
        /// </summary>
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Добавление нового партнера
        /// </summary>
        private void InsertPartner()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO Partners (PartnerName, PartnerTypeID, Rating, LegalAddress, DirectorName, Phone, Email)
                    VALUES (@PartnerName, @PartnerTypeID, @Rating, @LegalAddress, @DirectorName, @Phone, @Email)";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartnerName", txtPartnerName.Text.Trim());
                    
                    // Получаем ID выбранного типа партнера
                    if (cboPartnerType.SelectedItem != null)
                    {
                        var selectedType = (dynamic)cboPartnerType.SelectedItem;
                        command.Parameters.AddWithValue("@PartnerTypeID", selectedType.ID);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@PartnerTypeID", DBNull.Value);
                    }
                    
                    command.Parameters.AddWithValue("@Rating", (int)nudRating.Value);
                    command.Parameters.AddWithValue("@LegalAddress", txtAddress.Text.Trim());
                    command.Parameters.AddWithValue("@DirectorName", txtDirectorName.Text.Trim());
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    command.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Партнер успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Обновление данных партнера
        /// </summary>
        private void UpdatePartner()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    UPDATE Partners 
                    SET PartnerName = @PartnerName, 
                        PartnerTypeID = @PartnerTypeID, 
                        Rating = @Rating, 
                        LegalAddress = @LegalAddress, 
                        DirectorName = @DirectorName, 
                        Phone = @Phone, 
                        Email = @Email
                    WHERE PartnerID = @PartnerID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@PartnerName", txtPartnerName.Text.Trim());
                    
                    // Получаем ID выбранного типа партнера
                    if (cboPartnerType.SelectedItem != null)
                    {
                        var selectedType = (dynamic)cboPartnerType.SelectedItem;
                        command.Parameters.AddWithValue("@PartnerTypeID", selectedType.ID);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@PartnerTypeID", DBNull.Value);
                    }
                    
                    command.Parameters.AddWithValue("@Rating", (int)nudRating.Value);
                    command.Parameters.AddWithValue("@LegalAddress", txtAddress.Text.Trim());
                    command.Parameters.AddWithValue("@DirectorName", txtDirectorName.Text.Trim());
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    command.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    command.Parameters.AddWithValue("@PartnerID", currentPartnerRow["PartnerID"]);
                    
                    command.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Данные партнера успешно обновлены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена"
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
