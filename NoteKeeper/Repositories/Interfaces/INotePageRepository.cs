
using NoteKeeper.Models;

namespace NoteKeeper.Repositories.Interfaces;

public interface INotePageRepository
{
    Task<IEnumerable<NotePage>> GetAllAsync(string userId);

    Task<IEnumerable<NotePage>> GetByNotebookAsync(
        int notebookId, string userId);

    Task<IEnumerable<NotePage>> SearchAsync(
        string search, string userId);

    Task<IEnumerable<NotePage>> GetFavoritesAsync(string userId);

    Task<NotePage?> GetByIdAsync(int id, string userId);

    Task<int> CreateAsync(NotePage notePage);

    Task<bool> UpdateAsync(NotePage notePage);

    Task<bool> ToggleFavoriteAsync(int id, string userId);

    Task<bool> DeleteAsync(int id, string userId);
}
