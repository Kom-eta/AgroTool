using System;

namespace AgroTool.Models
{
    public class Request
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Position { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
        public string Status { get; set; } // New, InProgress, Resolved
    }
}