using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgroTool.Models;

namespace AgroTool.Database
{
    public class DatabaseContext
    {
        private readonly string _connectionString;

        public DatabaseContext()
        {
            // База данных будет создана в папке с программой
            string dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "farm.db");
            _connectionString = $"Data Source={dbPath};Version=3;";

            // Создаем базу данных и таблицы, если их нет
            InitializeDatabase();
        }

        public SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(_connectionString);
        }

        private void InitializeDatabase()
        {
            using (var connection = GetConnection())
            {
                connection.Open();

                // Создаем таблицу пользователей
                string createUserTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        FullName TEXT NOT NULL,
                        Email TEXT,
                        Position TEXT,  -- Новая колонка
                        Phone TEXT,      -- Новая колонка
                        Role TEXT NOT NULL,
                        CreatedAt DATETIME NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 1
                    );";

                using (var command = new SQLiteCommand(createUserTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                // Проверяем, есть ли колонки Position и Phone (для старых БД)
                try
                {
                    string checkPosition = "SELECT Position FROM Users LIMIT 1";
                    using (var cmd = new SQLiteCommand(checkPosition, connection))
                    {
                        cmd.ExecuteScalar();
                    }
                }
                catch
                {
                    // Добавляем недостающие колонки
                    using (var cmd = new SQLiteCommand("ALTER TABLE Users ADD COLUMN Position TEXT", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = new SQLiteCommand("ALTER TABLE Users ADD COLUMN Phone TEXT", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Создаем таблицу обращений к администратору
                string createRequestsTable = @"
                    CREATE TABLE IF NOT EXISTS Requests (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FullName TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        Position TEXT NOT NULL,
                        Message TEXT NOT NULL,
                        CreatedAt DATETIME NOT NULL,
                        IsRead INTEGER NOT NULL DEFAULT 0,
                        Status TEXT NOT NULL DEFAULT 'New'
                    );";

                using (var command = new SQLiteCommand(createRequestsTable, connection))
                {
                    command.ExecuteNonQuery();
                }

                try
                {
                    string checkStatus = "SELECT Status FROM Requests LIMIT 1";
                    using (var cmd = new SQLiteCommand(checkStatus, connection))
                    {
                        cmd.ExecuteScalar();
                    }
                }
                catch
                {
                    // Добавляем недостающую колонку
                    using (var cmd = new SQLiteCommand("ALTER TABLE Requests ADD COLUMN Status TEXT NOT NULL DEFAULT 'New'", connection))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                // Создаем тестового администратора, если таблица пуста
                string checkUsers = "SELECT COUNT(*) FROM Users";
                using (var command = new SQLiteCommand(checkUsers, connection))
                {
                    long count = (long)command.ExecuteScalar();
                    if (count == 0)
                    {
                        CreateDefaultAdmin(connection);
                    }
                }
            }
        }

        private void CreateDefaultAdmin(SQLiteConnection connection)
        {
            // Хэшируем пароль "admin123"
            string passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123");

            string insertAdmin = @"
                INSERT INTO Users (Username, PasswordHash, FullName, Email, Role, CreatedAt, IsActive)
                VALUES (@username, @passwordHash, @fullName, @email, @role, @createdAt, @isActive)";

            using (var command = new SQLiteCommand(insertAdmin, connection))
            {
                command.Parameters.AddWithValue("@username", "admin");
                command.Parameters.AddWithValue("@passwordHash", passwordHash);
                command.Parameters.AddWithValue("@fullName", "Администратор");
                command.Parameters.AddWithValue("@email", "admin@farm.local");
                command.Parameters.AddWithValue("@role", "Admin");
                command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                command.Parameters.AddWithValue("@isActive", 1);

                command.ExecuteNonQuery();
            }
        }
    }
}
