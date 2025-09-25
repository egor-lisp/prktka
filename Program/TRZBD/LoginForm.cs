using System;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    /// <summary>
    /// Форма авторизации пользователей
    /// </summary>
    public partial class LoginForm : Form
    {
        private string connectionString;

        public LoginForm(string connectionString)
        {
            this.connectionString = connectionString;
            InitializeComponent();
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Войти"
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                MessageBox.Show("Введите имя пользователя!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите пароль!", "Предупреждение", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                btnLogin.Enabled = false;
                btnLogin.Text = "Вход...";
                Application.DoEvents();

                var user = Authentication.Login(connectionString, txtUsername.Text.Trim(), txtPassword.Text);
                
                if (user != null)
                {
                    MessageBox.Show($"Добро пожаловать, {user.FullName}!\nРоль: {user.RoleName}", 
                        "Успешный вход", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверное имя пользователя или пароль!", "Ошибка авторизации", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при входе в систему:\n{ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = "Войти";
            }
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Отмена"
        /// </summary>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        /// <summary>
        /// Обработчик нажатия клавиши Enter в поле пароля
        /// </summary>
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnLogin_Click(sender, e);
                e.Handled = true;
            }
        }

        /// <summary>
        /// Обработчик нажатия клавиши Enter в поле имени пользователя
        /// </summary>
        private void txtUsername_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                txtPassword.Focus();
                e.Handled = true;
            }
        }

        /// <summary>
        /// Обработчик загрузки формы
        /// </summary>
        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
