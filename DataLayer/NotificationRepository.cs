using DataLayer;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;
namespace DataLayer
{
    public class NotificationLogResponseDto
    {
        public int Id { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime CreatedAt { get; set; }

        public string StatusLabel => IsSuccess ? "ناجح" : "فشل";
        public string FormattedDate => CreatedAt.ToString("yyyy-MM-dd hh:mm tt");
    }
    public interface INotificationRepository
    {
        Task LogNotificationAsync(string email, string subject, bool isSuccess, string errorMessage);
        Task<IEnumerable<NotificationLogResponseDto>> GetAllLogsAsync();
    }


    public class NotificationRepository : INotificationRepository
    {
        private readonly string _connectionString;

        public NotificationRepository(IConfiguration  config)
        {
            _connectionString = config.GetConnectionString("DefaultConnection")!;
        }

        public async Task LogNotificationAsync(string email, string subject, bool isSuccess, string errorMessage)
        {
            string spName = "sp_InsertNotificationLog";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                   
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.Add("@Email",SqlDbType.NVarChar,255).Value= email;
                    cmd.Parameters.Add("@Subject", SqlDbType.NVarChar, 255).Value = subject;
                    cmd.Parameters.Add("@IsSuccess", SqlDbType.Bit).Value= isSuccess;
                    cmd.Parameters.Add("@ErrorMessage", SqlDbType.NVarChar,-1).Value = (object?)errorMessage ?? DBNull.Value; 

                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                }
            }
        }

        public async Task<IEnumerable<NotificationLogResponseDto>> GetAllLogsAsync()
        {
            var logs = new List<NotificationLogResponseDto>();
            string spName = "sp_GetAllNotificationLogs";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    await conn.OpenAsync();

                    using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                    {
                        int idCol = reader.GetOrdinal("Id");
                        int emailCol = reader.GetOrdinal("RecipientEmail");
                        int subjectCol = reader.GetOrdinal("Subject");
                        int isSuccessCol = reader.GetOrdinal("IsSuccess");
                        int errorCol = reader.GetOrdinal("ErrorMessage");
                        int dateCol = reader.GetOrdinal("CreatedAt");

                        while (await reader.ReadAsync())
                        {
                            logs.Add(new NotificationLogResponseDto
                            {
                                Id = reader.GetInt32(idCol),
                                RecipientEmail = reader.GetString(emailCol),
                                Subject = reader.GetString(subjectCol),
                                IsSuccess = reader.GetBoolean(isSuccessCol),
                                ErrorMessage = reader.IsDBNull(errorCol) ? null : reader.GetString(errorCol),
                                CreatedAt = reader.GetDateTime(dateCol)
                            });
                        }
                    }
                }
            }
            return logs;
        }
    }

}




