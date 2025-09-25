using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRZBD
{
    static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Жёстко прописанная строка подключения:
            string connectionString = @"Server=.\SQLEXPRESS;Database=MasterPol_PartnersDB;Trusted_Connection=True;";
            
            // Показываем форму авторизации
            using (LoginForm loginForm = new LoginForm(connectionString))
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Если авторизация успешна, запускаем главную форму
                    Application.Run(new MainForm(connectionString));
                }
                else
                {
                    // Если пользователь отменил вход, завершаем приложение
                    Application.Exit();
                }
            }
        }
    }
}
