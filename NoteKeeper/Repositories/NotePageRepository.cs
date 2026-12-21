
using Dapper;
using Microsoft.Data.SqlClient;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;

namespace NoteKeeper.Repositories;

public class NotePageRepository : INotePageRepository
{
    private readonly string _connectionString;

    public NotePageRepository(IConfiguration configuration)
    {
        _connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string is missing.");
    }

    private SqlConnection CreateConnection()
        => new SqlConnection(_connectionString);

    public async Task<IEnumerable<NotePage>> GetAllAsync(string userId)
    {
        using var connection = CreateConnection();

        return await connection.QueryAsync<NotePage>(
            @"SELECT * FROM NotePages
              WHERE UserId = @UserId
              ORDER BY Id DESC",
            new { UserId = userId });
    }

    public async Task<IEnumerable<NotePage>> GetByNotebookAsync(
        int notebookId, string userId)
    {
        using var connection = CreateConnection();

        return await connection.QueryAsync<NotePage>(
            @"SELECT * FROM NotePages
              WHERE NotebookId = @NotebookId
              AND UserId = @UserId
              ORDER BY Id DESC",
            new { NotebookId = notebookId, UserId = userId });
    }

    public async Task<IEnumerable<NotePage>> SearchAsync(
        string search, string userId)
    {
        using var connection = CreateConnection();

        return await connection.QueryAsync<NotePage>(
            @"SELECT * FROM NotePages
              WHERE UserId = @UserId
              AND (Title LIKE @Search OR Content LIKE @Search)
              ORDER BY Id DESC",
            new
            {
                UserId = userId,
                Search = $"%{search}%"
            });
    }

    public async Task<IEnumerable<NotePage>> GetFavoritesAsync(
        string userId)
    {
        using var connection = CreateConnection();

        return await connection.QueryAsync<NotePage>(
            @"SELECT * FROM NotePages
              WHERE UserId = @UserId AND IsFavorite = 1
              ORDER BY Id DESC",
            new { UserId = userId });
    }

    public async Task<NotePage?> GetByIdAsync(int id, string userId)
    {
        using var connection = CreateConnection();

        return await connection.QueryFirstOrDefaultAsync<NotePage>(
            @"SELECT * FROM NotePages
              WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });
    }

    public async Task<int> CreateAsync(NotePage notePage)
    {
        using var connection = CreateConnection();

        return await connection.ExecuteScalarAsync<int>(
            @"INSERT INTO NotePages
              (Title, Content, NotebookId, UserId,
               IsFavorite, PaperStyle, ImagePath, CanvasData)
              VALUES
              (@Title, @Content, @NotebookId, @UserId,
               @IsFavorite, @PaperStyle, @ImagePath, @CanvasData);

              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            notePage);
    }

    public async Task<bool> UpdateAsync(NotePage notePage)
    {
        using var connection = CreateConnection();

        int rows = await connection.ExecuteAsync(
            @"UPDATE NotePages
              SET Title = @Title,
                  Content = @Content,
                  PaperStyle = @PaperStyle,
                  ImagePath = @ImagePath,
                  CanvasData = @CanvasData
              WHERE Id = @Id AND UserId = @UserId",
            notePage);

        return rows > 0;
    }

    public async Task<bool> ToggleFavoriteAsync(int id, string userId)
    {
        using var connection = CreateConnection();

        int rows = await connection.ExecuteAsync(
            @"UPDATE NotePages
              SET IsFavorite = CASE
                  WHEN IsFavorite = 1 THEN 0 ELSE 1 END
              WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });

        return rows > 0;
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        using var connection = CreateConnection();

        int rows = await connection.ExecuteAsync(
            @"DELETE FROM NotePages
              WHERE Id = @Id AND UserId = @UserId",
            new { Id = id, UserId = userId });

        return rows > 0;
    }
}
