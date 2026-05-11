using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using LurieNikitaMoneyManager.Helpers;
using LurieNikitaMoneyManager.Models;

namespace LurieNikitaMoneyManager.Services
{
    public class ReminderService
    {
        public async Task<List<ReminderModel>> GetRemindersAsync(int userId)
        {
            var list = new List<ReminderModel>();
            // 🔧 ИСПРАВЛЕНО: используем правильные имена колонок
            string query = "SELECT Id, Title, Description, DueDate, IsCompleted FROM Reminders WHERE UserId = @UserId ORDER BY DueDate DESC";

            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                await conn.OpenAsync();
                using (var reader = await cmd.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        list.Add(new ReminderModel
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Message = reader.IsDBNull(2) ? "" : reader.GetString(2), // Description → Message
                            RemindDate = reader.GetDateTime(3), // DueDate → RemindDate
                            IsDismissed = reader.GetBoolean(4) // IsCompleted → IsDismissed
                        });
                    }
                }
            }
            return list;
        }

        public async Task<bool> AddReminderAsync(int userId, string title, string message, DateTime date)
        {
            // 🔧 ИСПРАВЛЕНО: используем правильные имена колонок
            string query = "INSERT INTO Reminders (UserId, Title, Description, DueDate, IsCompleted) VALUES (@UserId, @Title, @Message, @Date, 0)";
            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@UserId", userId);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Message", (object)message ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Date", date);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> DeleteReminderAsync(int id)
        {
            string query = "DELETE FROM Reminders WHERE Id = @Id";
            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }

        public async Task<bool> DismissReminderAsync(int id)
        {
            // 🔧 ИСПРАВЛЕНО: IsCompleted вместо IsDismissed
            string query = "UPDATE Reminders SET IsCompleted = 1 WHERE Id = @Id";
            using (var conn = DatabaseConnection.GetSqlConnection())
            using (var cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                await conn.OpenAsync();
                return await cmd.ExecuteNonQueryAsync() > 0;
            }
        }
    }
}