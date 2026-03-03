using AgroTool.Database;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgroTool.Models;

namespace AgroTool.Database
{
    public class UserService
    {
        private readonly DatabaseContext _context;

        public UserService()
        {
            _context = new DatabaseContext();
        }

        public User Authenticate(string username, string password)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();

                // Просто ищем по логину, без IsActive
                string query = "SELECT * FROM Users WHERE Username = @username";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var user = new User
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Username = reader["Username"].ToString(),
                                PasswordHash = reader["PasswordHash"].ToString(),
                                FullName = reader["FullName"].ToString(),
                                Email = reader["Email"]?.ToString(),
                                Position = reader["Position"]?.ToString(),
                                Phone = reader["Phone"]?.ToString(),
                                Role = reader["Role"].ToString(),
                                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                                IsActive = reader["IsActive"] != DBNull.Value && Convert.ToInt32(reader["IsActive"]) == 1
                            };

                            // Проверяем пароль
                            if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                            {
                                return user;
                            }
                            else
                            {
                                // ВРЕМЕННО: покажем что пароль не совпадает
                                MessageBox.Show($"Пароль не совпадает для пользователя {username}");
                            }
                        }
                        else
                        {
                            // ВРЕМЕННО: покажем что пользователь не найден
                            MessageBox.Show($"Пользователь {username} не найден в БД");
                        }
                    }
                }
            }
            return null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Users ORDER BY Id DESC";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Username = reader["Username"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"]?.ToString(),
                            Position = reader["Position"]?.ToString(),
                            Phone = reader["Phone"]?.ToString(),
                            Role = reader["Role"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                            IsActive = Convert.ToBoolean(reader["IsActive"])
                        });
                    }
                }
            }
            return users;
        }

        public void AddUser(User user, string plainPassword)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
            INSERT INTO Users (Username, PasswordHash, FullName, Email, Position, Phone, Role, CreatedAt, IsActive)
            VALUES (@username, @passwordHash, @fullName, @email, @position, @phone, @role, @createdAt, @isActive)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", user.Username);
                    command.Parameters.AddWithValue("@passwordHash", BCrypt.Net.BCrypt.HashPassword(plainPassword));
                    command.Parameters.AddWithValue("@fullName", user.FullName);
                    command.Parameters.AddWithValue("@email", user.Email ?? "");
                    command.Parameters.AddWithValue("@position", user.Position ?? "");
                    command.Parameters.AddWithValue("@phone", user.Phone ?? "");
                    command.Parameters.AddWithValue("@role", user.Role);
                    command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                    command.Parameters.AddWithValue("@isActive", 1);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateUser(User user)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
            UPDATE Users 
            SET FullName = @fullName, 
                Email = @email,
                Position = @position,
                Phone = @phone,
                Role = @role
            WHERE Id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", user.Id);
                    command.Parameters.AddWithValue("@fullName", user.FullName);
                    command.Parameters.AddWithValue("@email", user.Email ?? "");
                    command.Parameters.AddWithValue("@position", user.Position ?? "");
                    command.Parameters.AddWithValue("@phone", user.Phone ?? "");
                    command.Parameters.AddWithValue("@role", user.Role);

                    command.ExecuteNonQuery();
                }
            }
        }

        public void DeleteUser(int userId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "DELETE FROM Users WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", userId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void ResetPassword(int userId, string newPassword)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Users SET PasswordHash = @password WHERE Id = @id";
                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@password", BCrypt.Net.BCrypt.HashPassword(newPassword));
                    command.Parameters.AddWithValue("@id", userId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public string GenerateRandomPassword()
        {
            // Простая генерация: 8 символов
            var chars = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz0123456789!@#$%";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }
}
