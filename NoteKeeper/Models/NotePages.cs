
namespace NoteKeeper.Models;

public class NotePage
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Content { get; set; }

    public int NotebookId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }

    public string PaperStyle { get; set; } = "blank";

    public string? ImagePath { get; set; }

    public string? CanvasData { get; set; }
}
