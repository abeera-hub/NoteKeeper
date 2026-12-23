
using Dapper;
using System.Data.Common;
using NoteKeeper.Data;
using Microsoft.Extensions.Configuration;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;

namespace NoteKeeper.Repositories
{
    public class NotebookRepository : INotebookRepository
    {
        private readonly IConfiguration _configuration;

        public NotebookRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private DbConnection CreateConnection()
        {
            return DbConnectionFactory.Create(_configuration);
        }

        public async Task<IEnumerable<Notebook>> GetAllAsync(string userId)
        {
            using var connection = CreateConnection();

            string sql = @"SELECT * FROM Notebooks
                           WHERE UserId = @UserId";

            return await connection.QueryAsync<Notebook>(
                sql, new { UserId = userId });
        }

        public async Task<Notebook?> GetByIdAsync(int id, string userId)
        {
            using var connection = CreateConnection();

            string sql = @"SELECT * FROM Notebooks
                           WHERE Id = @Id AND UserId = @UserId";

            return await connection.QueryFirstOrDefaultAsync<Notebook>(
                sql, new { Id = id, UserId = userId });
        }

        public async Task<int> CreateAsync(Notebook notebook)
        {
            using var connection = CreateConnection();

            string sql = @"INSERT INTO Notebooks (Title, Description, UserId)
                           VALUES (@Title, @Description, @UserId); "
                         + DbConnectionFactory.NewIdSql(connection);

            return await connection.ExecuteScalarAsync<int>(sql, notebook);
        }

        public async Task<bool> UpdateAsync(Notebook notebook)
        {
            using var connection = CreateConnection();

            string sql = @"UPDATE Notebooks
                           SET Title = @Title, Description = @Description
                           WHERE Id = @Id AND UserId = @UserId";

            int rows = await connection.ExecuteAsync(sql, notebook);

            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            using var connection = CreateConnection();

            // Remove the notebook's pages too, so they are not left behind.
            await connection.OpenAsync();
            using var transaction = await connection.BeginTransactionAsync();

            await connection.ExecuteAsync(
                "DELETE FROM NotePages WHERE NotebookId = @Id AND UserId = @UserId",
                new { Id = id, UserId = userId }, transaction);

            int rows = await connection.ExecuteAsync(
                "DELETE FROM Notebooks WHERE Id = @Id AND UserId = @UserId",
                new { Id = id, UserId = userId }, transaction);

            await transaction.CommitAsync();

            return rows > 0;
        }
    }
}
