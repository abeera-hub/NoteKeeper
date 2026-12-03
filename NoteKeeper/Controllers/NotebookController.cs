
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

    {
        _notebookRepository = notebookRepository;
        _memoryCache = memoryCache;
    }

    private string GetUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)!;
    }

    private string GetCacheKey()
    {
        return $"Notebooks_{GetUserId()}";
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // Get notebooks from cache or database
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {

        return Json(notebooks);
    }

    // Create notebook and refresh cache
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm] Notebook notebook)
    {
        if (string.IsNullOrWhiteSpace(notebook.Title))
        {
            return BadRequest(new { message = "Notebook title is required." });
        }


        int id = await _notebookRepository.CreateAsync(notebook);

        _memoryCache.Remove($"Notebooks_{userId}");

        return Json(new { success = true, id });
    }

    // Update notebook and refresh cache
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update([FromForm] Notebook notebook)
    {
        if (string.IsNullOrWhiteSpace(notebook.Title))
        {
            return BadRequest(new { message = "Notebook title is required." });
        }


        bool updated = await _notebookRepository.UpdateAsync(notebook);

        if (!updated)
        {
            return NotFound(new { message = "Notebook not found." });
        }

        _memoryCache.Remove($"Notebooks_{userId}");

        return Json(new { success = true });
    }

    // Delete notebook and refresh cache
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {

        if (!deleted)
        {
            return NotFound(new { message = "Notebook not found." });
        }

        _memoryCache.Remove($"Notebooks_{userId}");

        return Json(new { success = true });
    }
}
