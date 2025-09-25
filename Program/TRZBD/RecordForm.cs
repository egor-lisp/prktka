using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    public partial class RecordForm : Form
    {
        private string connectionString;
        private string tableName;
        private DataRow currentRow;
        private bool isEditMode;
        private List<Control> inputControls;
        private List<string> identityColumns = new List<string>();
        private Dictionary<string, ComboBox> foreignKeyCombos = new Dictionary<string, ComboBox>();
        private Dictionary<string, string> foreignKeyReferences = new Dictionary<string, string>();

        public RecordForm(string connectionString, string tableName, DataRow row = null)
        {
            this.connectionString = connectionString;
            this.tableName = tableName;
            this.currentRow = row;
            this.isEditMode = row != null;
            this.inputControls = new List<Control>();
            InitializeComponent();
            LoadTableStructure();
            if (isEditMode)
            {
                LoadCurrentData();
                lblTitle.Text = "Редактировать запись";
            }
        }

        private void LoadTableStructure()
        {
            try
            {
                int yPosition = 60;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Определяем внешние ключи
                    using (SqlCommand fkCmd = new SqlCommand($@"
                        SELECT cu.COLUMN_NAME, pk.TABLE_NAME AS REFERENCED_TABLE, pk.COLUMN_NAME AS REFERENCED_COLUMN
                        FROM INFORMATION_SCHEMA.REFERENTIAL_CONSTRAINTS rc
                        INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE cu ON rc.CONSTRAINT_NAME = cu.CONSTRAINT_NAME
                        INNER JOIN (
                            SELECT tc.TABLE_NAME, kcu.COLUMN_NAME, tc.CONSTRAINT_NAME
                            FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc
                            INNER JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE kcu ON tc.CONSTRAINT_NAME = kcu.CONSTRAINT_NAME
                            WHERE tc.CONSTRAINT_TYPE = 'PRIMARY KEY'
                        ) pk ON rc.UNIQUE_CONSTRAINT_NAME = pk.CONSTRAINT_NAME
                        WHERE cu.TABLE_NAME = '{tableName}'", connection))
                    {
                        using (SqlDataReader fkReader = fkCmd.ExecuteReader())
                        {
                            while (fkReader.Read())
                            {
                                string col = fkReader["COLUMN_NAME"].ToString();
                                string refTable = fkReader["REFERENCED_TABLE"].ToString();
                                string refCol = fkReader["REFERENCED_COLUMN"].ToString();
                                foreignKeyReferences[col] = refTable + "." + refCol;
                            }
                        }
                    }
                    // Получаем структуру таблицы и определяем identity-колонки
                    using (SqlCommand command = new SqlCommand($@"
                        SELECT c.COLUMN_NAME, c.DATA_TYPE, c.IS_NULLABLE, c.COLUMN_DEFAULT, 
                               COLUMNPROPERTY(object_id(c.TABLE_SCHEMA + '.' + c.TABLE_NAME), c.COLUMN_NAME, 'IsIdentity') AS IsIdentity
                        FROM INFORMATION_SCHEMA.COLUMNS c
                        WHERE c.TABLE_NAME = '{tableName}'
                        ORDER BY c.ORDINAL_POSITION", connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string columnName = reader["COLUMN_NAME"].ToString();
                                string dataType = reader["DATA_TYPE"].ToString();
                                string isNullable = reader["IS_NULLABLE"].ToString();
                                string defaultValue = reader["COLUMN_DEFAULT"]?.ToString() ?? "";
                                bool isIdentity = reader["IsIdentity"] != DBNull.Value && Convert.ToInt32(reader["IsIdentity"]) == 1;
                                if (isIdentity)
                                {
                                    identityColumns.Add(columnName);
                                    continue;
                                }
                                // Если это внешний ключ — создаём ComboBox
                                if (foreignKeyReferences.ContainsKey(columnName))
                                {
                                    Label lbl = new Label();
                                    lbl.Text = columnName + ":";
                                    lbl.Location = new Point(20, yPosition);
                                    lbl.Size = new Size(150, 20);
                                    lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                    this.Controls.Add(lbl);
                                    ComboBox cb = new ComboBox();
                                    cb.DropDownStyle = ComboBoxStyle.DropDownList;
                                    cb.Location = new Point(180, yPosition);
                                    cb.Size = new Size(250, 25);
                                    cb.Name = "cb_" + columnName;
                                    cb.Tag = columnName;
                                    // Загружаем значения из родительской таблицы через отдельное соединение
                                    string[] refInfo = foreignKeyReferences[columnName].Split('.');
                                    string refTable = refInfo[0];
                                    string refCol = refInfo[1];
                                    using (SqlConnection refConn = new SqlConnection(connectionString))
                                    {
                                        refConn.Open();
                                        using (SqlCommand refCmd = new SqlCommand($"SELECT DISTINCT [{refCol}] FROM [{refTable}] ORDER BY [{refCol}]", refConn))
                                        using (SqlDataReader refReader = refCmd.ExecuteReader())
                                        {
                                            while (refReader.Read())
                                            {
                                                cb.Items.Add(refReader[refCol].ToString());
                                            }
                                        }
                                    }
                                    if (cb.Items.Count > 0) cb.SelectedIndex = 0;
                                    this.Controls.Add(cb);
                                    inputControls.Add(cb);
                                    foreignKeyCombos[columnName] = cb;
                                    yPosition += 35;
                                    continue;
                                }
                                // Обычное поле
                                Label lbl2 = new Label();
                                lbl2.Text = columnName + ":";
                                lbl2.Location = new Point(20, yPosition);
                                lbl2.Size = new Size(150, 20);
                                lbl2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                                this.Controls.Add(lbl2);
                                Control inputControl = CreateInputControl(dataType, defaultValue);
                                inputControl.Location = new Point(180, yPosition);
                                inputControl.Size = new Size(250, 25);
                                inputControl.Name = "txt_" + columnName;
                                inputControl.Tag = columnName;
                                this.Controls.Add(inputControl);
                                inputControls.Add(inputControl);
                                yPosition += 35;
                            }
                        }
                    }
                }
                this.Height = Math.Min(yPosition + 100, 600);
                this.ClientSize = new Size(450, this.Height - 40);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки структуры таблицы: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Control CreateInputControl(string dataType, string defaultValue)
        {
            dataType = dataType.ToLower();
            
            if (dataType.Contains("bit") || dataType.Contains("bool"))
            {
                CheckBox chk = new CheckBox();
                chk.Text = "Да";
                return chk;
            }
            else if (dataType.Contains("date") || dataType.Contains("time"))
            {
                DateTimePicker dtp = new DateTimePicker();
                dtp.Format = DateTimePickerFormat.Short;
                return dtp;
            }
            else if (dataType.Contains("text") || dataType.Contains("char"))
            {
                TextBox txt = new TextBox();
                if (!string.IsNullOrEmpty(defaultValue))
                {
                    txt.Text = defaultValue.Replace("'", "").Replace("(", "").Replace(")", "");
                }
                return txt;
            }
            else if (dataType.Contains("int") || dataType.Contains("decimal") || dataType.Contains("float") || dataType.Contains("money"))
            {
                NumericUpDown nud = new NumericUpDown();
                nud.Maximum = decimal.MaxValue;
                nud.Minimum = decimal.MinValue;
                if (!string.IsNullOrEmpty(defaultValue))
                {
                    decimal.TryParse(defaultValue.Replace("'", "").Replace("(", "").Replace(")", ""), out decimal val);
                    nud.Value = val;
                }
                return nud;
            }
            else
            {
                TextBox txt = new TextBox();
                if (!string.IsNullOrEmpty(defaultValue))
                {
                    txt.Text = defaultValue.Replace("'", "").Replace("(", "").Replace(")", "");
                }
                return txt;
            }
        }

        private void LoadCurrentData()
        {
            if (currentRow == null) return;
            foreach (Control control in inputControls)
            {
                string columnName = control.Tag.ToString();
                if (identityColumns.Contains(columnName)) continue; // identity-поля не отображаем
                if (currentRow.Table.Columns.Contains(columnName))
                {
                    object value = currentRow[columnName];
                    if (value != DBNull.Value)
                    {
                        SetControlValue(control, value);
                    }
                }
            }
        }

        private void SetControlValue(Control control, object value)
        {
            if (control is TextBox txt)
            {
                txt.Text = value.ToString();
            }
            else if (control is NumericUpDown nud)
            {
                if (decimal.TryParse(value.ToString(), out decimal numValue))
                {
                    nud.Value = numValue;
                }
            }
            else if (control is DateTimePicker dtp)
            {
                if (DateTime.TryParse(value.ToString(), out DateTime dateValue))
                {
                    dtp.Value = dateValue;
                }
            }
            else if (control is CheckBox chk)
            {
                chk.Checked = Convert.ToBoolean(value);
            }
        }

        private object GetControlValue(Control control)
        {
            if (control is TextBox txt)
            {
                return string.IsNullOrEmpty(txt.Text) ? DBNull.Value : (object)txt.Text;
            }
            else if (control is NumericUpDown nud)
            {
                return nud.Value;
            }
            else if (control is DateTimePicker dtp)
            {
                return dtp.Value;
            }
            else if (control is CheckBox chk)
            {
                return chk.Checked;
            }
            else if (control is ComboBox cb)
            {
                return cb.SelectedItem ?? DBNull.Value;
            }
            return DBNull.Value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Проверка: все ComboBox для внешних ключей должны быть выбраны
            foreach (var kvp in foreignKeyCombos)
            {
                if (kvp.Value.SelectedItem == null)
                {
                    MessageBox.Show($"Пожалуйста, выберите значение для поля '{kvp.Key}'!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    kvp.Value.Focus();
                    return;
                }
            }
            try
            {
                if (isEditMode)
                {
                    UpdateRecord();
                }
                else
                {
                    InsertRecord();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InsertRecord()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                List<string> columns = new List<string>();
                List<string> values = new List<string>();
                List<SqlParameter> parameters = new List<SqlParameter>();

                foreach (Control control in inputControls)
                {
                    string columnName = control.Tag.ToString();
                    if (identityColumns.Contains(columnName)) continue; // Не добавляем identity-поля
                    object value = GetControlValue(control);
                    
                    columns.Add($"[{columnName}]");
                    values.Add($"@{columnName}");
                    parameters.Add(new SqlParameter($"@{columnName}", value));
                }

                string query = $"INSERT INTO [{tableName}] ({string.Join(", ", columns)}) VALUES ({string.Join(", ", values)})";
                
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());
                    command.ExecuteNonQuery();
                }
            }
            
            MessageBox.Show("Запись успешно добавлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateRecord()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                
                List<string> setClauses = new List<string>();
                List<SqlParameter> parameters = new List<SqlParameter>();

                foreach (Control control in inputControls)
                {
                    string columnName = control.Tag.ToString();
                    if (identityColumns.Contains(columnName)) continue; // identity-поля не редактируем
                    object value = GetControlValue(control);
                    
                    setClauses.Add($"[{columnName}] = @{columnName}");
                    parameters.Add(new SqlParameter($"@{columnName}", value));
                }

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
                        if (currentRow.Table.Columns.Contains(primaryKeyColumn))
                        {
                            primaryKeyValue = currentRow[primaryKeyColumn];
                        }
                    }
                }

                if (string.IsNullOrEmpty(primaryKeyColumn) || primaryKeyValue == null)
                {
                    throw new Exception("Не удалось определить первичный ключ для обновления записи");
                }

                string query = $"UPDATE [{tableName}] SET {string.Join(", ", setClauses)} WHERE [{primaryKeyColumn}] = @pkValue";
                parameters.Add(new SqlParameter("@pkValue", primaryKeyValue));
                
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddRange(parameters.ToArray());
                    command.ExecuteNonQuery();
                }
            }
            
            MessageBox.Show("Запись успешно обновлена!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
} 