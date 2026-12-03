
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;

namespace NoteKeeper.Repositories
{
    public class NotePageRepository : INotePageRepository
    {
        private readonly string _connectionString;

        public NotePageRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }

        private SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public async Task<IEnumerable<NotePage>> GetAllAsync(string userId)
        {
            using var connection = CreateConnection();

            string sql = @"SELECT * FROM NotePages
                           WHERE UserId = @UserId";

            return await connection.QueryAsync<NotePage>(
                sql, new { UserId = userId });
        }

        public async Task<IEnumerable<NotePage>> GetByNotebookAsync(int notebookId, string userId)
        {
            using var connection = CreateConnection();

            string sql = @"SELECT * FROM NotePages
                           WHERE NotebookId = @NotebookId
                           AND UserId = @UserId";

            return await connection.QueryAsync<NotePage>(
                sql, new { NotebookId = notebookId, UserId = userId });
        }

        public async Task<NotePage?> GetByIdAsync(int id, string userId)
        {
            using var connection = CreateConnection();

            string sql = @"SELECT * FROM NotePages
                           WHERE Id = @Id AND UserId = @UserId";

            return await connection.QueryFirstOrDefaultAsync<NotePage>(
                sql, new { Id = id, UserId = userId });
        }

        public async Task<int> CreateAsync(NotePage notePage)
        {
            using var connection = CreateConnection();

            string sql = @"INSERT INTO NotePages
                           (Title, Content, NotebookId, UserId)
                           VALUES
                           (@Title, @Content, @NotebookId, @UserId);

                           SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return await connection.ExecuteScalarAsync<int>(sql, notePage);
        }

        public async Task<bool> UpdateAsync(NotePage notePage)
        {
            using var connection = CreateConnection();

            string sql = @"UPDATE NotePages
                           SET Title = @Title,
                               Content = @Content
                           WHERE Id = @Id AND UserId = @UserId";

            int rows = await connection.ExecuteAsync(sql, notePage);

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            using var connection = CreateConnection();

            string sql = @"DELETE FROM NotePages
                           WHERE Id = @Id AND UserId = @UserId";

            int rows = await connection.ExecuteAsync(
                sql, new { Id = id, UserId = userId });

            return rows > 0;
        }
    }
}
