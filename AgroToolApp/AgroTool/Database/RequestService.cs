using System;
using System.Collections.Generic;
using System.Data.SQLite;
using AgroTool.Models;

namespace AgroTool.Database
{
    public class RequestService
    {
        private readonly DatabaseContext _context;

        public RequestService()
        {
            _context = new DatabaseContext();
        }

        public void CreateRequest(Request request)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = @"
                    INSERT INTO Requests (FullName, Email, Position, Message, CreatedAt, IsRead, Status)
                    VALUES (@fullName, @email, @position, @message, @createdAt, @isRead, @status)";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@fullName", request.FullName);
                    command.Parameters.AddWithValue("@email", request.Email);
                    command.Parameters.AddWithValue("@position", request.Position);
                    command.Parameters.AddWithValue("@message", request.Message);
                    command.Parameters.AddWithValue("@createdAt", DateTime.Now);
                    command.Parameters.AddWithValue("@isRead", false);
                    command.Parameters.AddWithValue("@status", "New");

                    command.ExecuteNonQuery();
                }
            }
        }

        public List<Request> GetAllRequests()
        {
            var requests = new List<Request>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Requests ORDER BY CreatedAt DESC";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        requests.Add(new Request
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Position = reader["Position"].ToString(),
                            Message = reader["Message"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                            IsRead = Convert.ToBoolean(reader["IsRead"]),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
            return requests;
        }

        public List<Request> GetUnreadRequests()
        {
            var requests = new List<Request>();

            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT * FROM Requests WHERE IsRead = 0 ORDER BY CreatedAt DESC";

                using (var command = new SQLiteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        requests.Add(new Request
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Position = reader["Position"].ToString(),
                            Message = reader["Message"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                            IsRead = Convert.ToBoolean(reader["IsRead"]),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
            return requests;
        }

        public void MarkAsRead(int requestId)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Requests SET IsRead = 1 WHERE Id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", requestId);
                    command.ExecuteNonQuery();
                }
            }
        }

        public void UpdateStatus(int requestId, string status)
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "UPDATE Requests SET Status = @status WHERE Id = @id";

                using (var command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", requestId);
                    command.Parameters.AddWithValue("@status", status);
                    command.ExecuteNonQuery();
                }
            }
        }

        public int GetUnreadCount()
        {
            using (var connection = _context.GetConnection())
            {
                connection.Open();
                string query = "SELECT COUNT(*) FROM Requests WHERE IsRead = 0";
                using (var command = new SQLiteCommand(query, connection))
                {
                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }
    }
}