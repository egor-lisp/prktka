using System;
using System.Data;
using System.Data.SqlClient;

namespace TRZBD
{
    /// <summary>
    /// Класс для управления авторизацией и ролями пользователей
    /// </summary>
    public static class Authentication
    {
        public enum UserRole
        {
            Admin = 1,      // Администратор - полный доступ
            Manager = 2,    // Менеджер - управление партнерами и продажами
            Supplier = 3,   // Поставщик - просмотр заказов и поставок
            Partner = 4     // Партнер - просмотр своих данных и заказов
        }

        public class UserInfo
        {
            public int UserID { get; set; }
            public string Username { get; set; }
            public string FullName { get; set; }
            public UserRole Role { get; set; }
            public string RoleName { get; set; }
            public int? PartnerID { get; set; } // Для партнеров - их ID
            public DateTime LoginTime { get; set; }
        }

        private static UserInfo _currentUser;
        public static UserInfo CurrentUser => _currentUser;

        /// <summary>
        /// Проверяет логин и пароль пользователя
        /// </summary>
        /// <param name="connectionString">Строка подключения к БД</param>
        /// <param name="username">Имя пользователя</param>
        /// <param name="password">Пароль</param>
        /// <returns>Информация о пользователе или null если авторизация не удалась</returns>
        public static UserInfo Login(string connectionString, string username, string password)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                        SELECT u.UserID, u.Username, u.FullName, u.RoleID, r.RoleName, u.PartnerID
                        FROM Users u
                        INNER JOIN Roles r ON u.RoleID = r.RoleID
                        WHERE u.Username = @Username AND u.Password = @Password AND u.IsActive = 1";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                _currentUser = new UserInfo
                                {
                                    UserID = Convert.ToInt32(reader["UserID"]),
                                    Username = reader["Username"].ToString(),
                                    FullName = reader["FullName"].ToString(),
                                    Role = (UserRole)Convert.ToInt32(reader["RoleID"]),
                                    RoleName = reader["RoleName"].ToString(),
                                    PartnerID = reader["PartnerID"] == DBNull.Value ? null : (int?)Convert.ToInt32(reader["PartnerID"]),
                                    LoginTime = DateTime.Now
                                };

                                // Обновляем время последнего входа
                                reader.Close();
                                UpdateLastLogin(connection, _currentUser.UserID);

                                return _currentUser;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка авторизации: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Обновляет время последнего входа пользователя
        /// </summary>
        private static void UpdateLastLogin(SqlConnection connection, int userId)
        {
            try
            {
                string query = "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UserID";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserID", userId);
                    command.ExecuteNonQuery();
                }
            }
            catch
            {
                // Игнорируем ошибки обновления времени входа
            }
        }

        /// <summary>
        /// Выход из системы
        /// </summary>
        public static void Logout()
        {
            _currentUser = null;
        }

        /// <summary>
        /// Проверяет, имеет ли текущий пользователь права для выполнения действия
        /// </summary>
        public static bool HasPermission(string permission)
        {
            if (_currentUser == null) return false;

            switch (_currentUser.Role)
            {
                case UserRole.Admin:
                    return true; // Админ имеет все права

                case UserRole.Manager:
                    switch (permission)
                    {
                        case "view_partners":
                        case "add_partner":
                        case "edit_partner":
                        case "delete_partner":
                        case "view_sales":
                        case "add_sale":
                        case "edit_sale":
                        case "view_products":
                        case "view_reports":
                        case "view_materials_calculator":
                            return true;
                        default:
                            return false;
                    }

                case UserRole.Supplier:
                    switch (permission)
                    {
                        case "view_orders":
                        case "view_materials":
                        case "view_supplier_orders":
                            return true;
                        default:
                            return false;
                    }

                case UserRole.Partner:
                    switch (permission)
                    {
                        case "view_own_data":
                        case "view_own_orders":
                        case "view_own_sales":
                            return true;
                        default:
                            return false;
                    }

                default:
                    return false;
            }
        }

        /// <summary>
        /// Получает название роли на русском языке
        /// </summary>
        public static string GetRoleDisplayName(UserRole role)
        {
            switch (role)
            {
                case UserRole.Admin:
                    return "Администратор";
                case UserRole.Manager:
                    return "Менеджер";
                case UserRole.Supplier:
                    return "Поставщик";
                case UserRole.Partner:
                    return "Партнер";
                default:
                    return "Неизвестная роль";
            }
        }

        /// <summary>
        /// Проверяет, авторизован ли пользователь
        /// </summary>
        public static bool IsAuthenticated => _currentUser != null;
    }
}
