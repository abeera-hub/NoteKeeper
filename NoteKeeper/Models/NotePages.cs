using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.RegularExpressions;

namespace NoteKeeper.Models;

public class NotePage
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Please enter a page title.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Content { get; set; }

    public int NotebookId { get; set; }

    public string UserId { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }

    public string PaperStyle { get; set; } = "blank";

    public string? ImagePath { get; set; }

    public string? CanvasData { get; set; }

    // Plain-text preview for the cards (not stored in the database).
    public string Preview
    {
        get
        {
            var text = WebUtility.HtmlDecode(
                Regex.Replace(Content ?? "", "<.*?>", " ")).Trim();

            if (text.Length == 0) return "No content yet";

            return text.Length > 100 ? text[..100] + "..." : text;
        }
    }
}
