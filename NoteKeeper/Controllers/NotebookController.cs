
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;
using System.Security.Claims;

namespace NoteKeeper.Controllers;

[Authorize]
public class NotebookController : Controller
{
    private readonly INotebookRepository _notebookRepository;
    private readonly IMemoryCache _memoryCache;

    public NotebookController(
        INotebookRepository notebookRepository,
        IMemoryCache memoryCache)
    {
        _notebookRepository = notebookRepository;
        _memoryCache = memoryCache;
    }

    private string UserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private string CacheKey => $"Notebooks_{UserId}";

    [HttpGet]
    public IActionResult Index()
    {
        HttpContext.Session.SetString("LastSection", "Notebooks");
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        if (!_memoryCache.TryGetValue(
            CacheKey, out IEnumerable<Notebook>? notebooks))
        {
            notebooks = await _notebookRepository.GetAllAsync(UserId);

            _memoryCache.Set(
                CacheKey,
                notebooks,
                TimeSpan.FromMinutes(10));
        }

        return Json(notebooks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Notebook notebook)
    {
        if (string.IsNullOrWhiteSpace(notebook.Title))
            return BadRequest(new { message = "Title is required." });

        notebook.UserId = UserId;

        int id = await _notebookRepository.CreateAsync(notebook);

        _memoryCache.Remove(CacheKey);

        return Json(new { success = true, id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(Notebook notebook)
    {
        if (string.IsNullOrWhiteSpace(notebook.Title))
            return BadRequest(new { message = "Title is required." });

        notebook.UserId = UserId;

        bool updated = await _notebookRepository.UpdateAsync(notebook);

        if (!updated)
            return NotFound();

        _memoryCache.Remove(CacheKey);

        return Json(new { success = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        bool deleted = await _notebookRepository.DeleteAsync(id, UserId);

        if (!deleted)
            return NotFound();

        _memoryCache.Remove(CacheKey);

        return Json(new { success = true });
    }
}
