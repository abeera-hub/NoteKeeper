
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;

namespace NoteKeeper.Controllers
{
    [Authorize]
    public class NotesController : Controller
    {
        private readonly INotePageRepository _noteRepository;
        private readonly INotebookRepository _notebookRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly IWebHostEnvironment _environment;

        private static readonly string[] PaperStyles = { "blank", "lined", "grid" };
        private static readonly string[] ImageTypes =
            { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxImageBytes = 5 * 1024 * 1024;

        public NotesController(
            INotePageRepository noteRepository,
            INotebookRepository notebookRepository,
            UserManager<ApplicationUser> userManager,
            IWebHostEnvironment environment)
        {
            _noteRepository = noteRepository;
            _notebookRepository = notebookRepository;
            _userManager = userManager;
            _environment = environment;
        }

        // Display all notes
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var notes = await _noteRepository.GetAllAsync(userId!);
            return View(notes);
        }

        // Favourite notes only
        public async Task<IActionResult> Favorites()
        {
            var userId = _userManager.GetUserId(User);
            var notes = await _noteRepository.GetFavoritesAsync(userId!);

            ViewBag.Heading = "Favourite Notes";
            ViewBag.EmptyMessage = "You have no favourite notes yet.";
            return View("Index", notes);
        }

        // Search by title or content
        public async Task<IActionResult> Search(string? query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return RedirectToAction(nameof(Index));

            var userId = _userManager.GetUserId(User);
            var notes = await _noteRepository.SearchAsync(query.Trim(), userId!);

            ViewBag.Query = query;
            ViewBag.Heading = "Search Results";
            ViewBag.EmptyMessage = "No notes match your search.";
            return View("Index", notes);
        }

        // Printable page (use "Save as PDF" in the print window)
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var userId = _userManager.GetUserId(User);
            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            return View("Print", note);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadImage(int id, IFormFile? image)
        {
            var userId = _userManager.GetUserId(User);
            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            var extension = Path.GetExtension(image?.FileName ?? "")
                .ToLowerInvariant();

            if (image == null || image.Length == 0 ||
                image.Length > MaxImageBytes || !ImageTypes.Contains(extension))
            {
                TempData["ImageError"] =
                    "Choose a JPG, PNG, GIF or WEBP image up to 5 MB.";
                return RedirectToAction(nameof(Edit), new { id });
            }

            var folder = Path.Combine(_environment.WebRootPath, "uploads");
            Directory.CreateDirectory(folder);

            var fileName = $"{Guid.NewGuid():N}{extension}";

            await using (var stream =
                System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                await image.CopyToAsync(stream);
            }

            note.ImagePath = $"/uploads/{fileName}";
            await _noteRepository.UpdateAsync(note);

            return RedirectToAction(nameof(Edit), new { id });
        }

        // Display notes of a notebook
        public async Task<IActionResult> ByNotebook(int notebookId)
        {
            var userId = _userManager.GetUserId(User);

            var notebook = await _notebookRepository.GetByIdAsync(
                notebookId, userId!);

            if (notebook == null)
                return NotFound();

            var notes = await _noteRepository.GetByNotebookAsync(
                notebookId, userId!);

            ViewBag.Notebook = notebook;
            return View(notes);
        }

        // Open create note page
        [HttpGet]
        public async Task<IActionResult> Create(int notebookId)
        {
            var userId = _userManager.GetUserId(User);

            var notebook = await _notebookRepository.GetByIdAsync(
                notebookId, userId!);

            if (notebook == null)
                return NotFound();

            ViewBag.Notebook = notebook;
            return View(new NotePage { NotebookId = notebookId });
        }

        // Save new note
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NotePage notePage)
        {
            var userId = _userManager.GetUserId(User);

            var notebook = await _notebookRepository.GetByIdAsync(
                notePage.NotebookId, userId!);

            if (notebook == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                notePage.Id = 0;
                notePage.UserId = userId!;
                notePage.IsFavorite = false;
                notePage.ImagePath = null;
                notePage.PaperStyle = CleanPaperStyle(notePage.PaperStyle);
                await _noteRepository.CreateAsync(notePage);

                return RedirectToAction(
                    nameof(ByNotebook),
                    new { notebookId = notePage.NotebookId });
            }

            ViewBag.Notebook = notebook;
            return View(notePage);
        }

        // Open edit note page
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            return View(note);
        }

        // Save edited note
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, NotePage notePage)
        {
            var userId = _userManager.GetUserId(User);

            var existingNote = await _noteRepository.GetByIdAsync(
                id, userId!);

            if (existingNote == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                existingNote.Title = notePage.Title;
                existingNote.Content = notePage.Content;
                existingNote.PaperStyle = CleanPaperStyle(notePage.PaperStyle);
                existingNote.CanvasData = notePage.CanvasData;

                await _noteRepository.UpdateAsync(existingNote);

                return RedirectToAction(
                    nameof(ByNotebook),
                    new { notebookId = existingNote.NotebookId });
            }

            // Keep what was typed, plus the values the form does not send.
            notePage.Id = existingNote.Id;
            notePage.NotebookId = existingNote.NotebookId;
            notePage.ImagePath = existingNote.ImagePath;
            return View(notePage);
        }

        // Add or remove favourite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            bool changed = await _noteRepository.ToggleFavoriteAsync(
                id, userId!);

            if (!changed)
                return NotFound();

            return ReturnTo(returnUrl, note.NotebookId);
        }

        // Delete note
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, string? returnUrl)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            await _noteRepository.DeleteAsync(id, userId!);

            return ReturnTo(returnUrl, note.NotebookId);
        }

        // Go back to the page the button was pressed on.
        private IActionResult ReturnTo(string? returnUrl, int notebookId)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction(nameof(ByNotebook), new { notebookId });
        }

        private static string CleanPaperStyle(string? style)
            => PaperStyles.Contains(style) ? style! : "blank";
    }
}
