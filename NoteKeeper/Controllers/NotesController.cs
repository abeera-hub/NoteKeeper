
using Microsoft.AspNetCore.Authorization;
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

        public NotesController(
            INotePageRepository noteRepository,
            INotebookRepository notebookRepository,
            UserManager<ApplicationUser> userManager)
        {
            _noteRepository = noteRepository;
            _notebookRepository = notebookRepository;
            _userManager = userManager;
        }

        // Display all notes
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var notes = await _noteRepository.GetAllAsync(userId!);
            return View(notes);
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
            return View();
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
                notePage.UserId = userId!;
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

                await _noteRepository.UpdateAsync(existingNote);

                return RedirectToAction(
                    nameof(ByNotebook),
                    new { notebookId = existingNote.NotebookId });
            }

            return View(notePage);
        }

        // Add or remove favourite
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFavorite(int id)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            bool changed = await _noteRepository.ToggleFavoriteAsync(
                id, userId!);

            if (!changed)
                return NotFound();

            return RedirectToAction(
                nameof(ByNotebook),
                new { notebookId = note.NotebookId });
        }

        // Delete note
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var note = await _noteRepository.GetByIdAsync(id, userId!);

            if (note == null)
                return NotFound();

            await _noteRepository.DeleteAsync(id, userId!);

            return RedirectToAction(
                nameof(ByNotebook),
                new { notebookId = note.NotebookId });
        }
    }
}
