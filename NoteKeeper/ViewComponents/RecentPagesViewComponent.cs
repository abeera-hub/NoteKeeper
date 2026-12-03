
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NoteKeeper.Models;
using NoteKeeper.Repositories.Interfaces;

namespace NoteKeeper.ViewComponents
{
    public class RecentPagesViewComponent : ViewComponent
    {
        private readonly INotePageRepository _noteRepository;
        private readonly UserManager<ApplicationUser> _userManager;

        public RecentPagesViewComponent(
            INotePageRepository noteRepository,
            UserManager<ApplicationUser> userManager)
        {
            _noteRepository = noteRepository;
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = _userManager.GetUserId(HttpContext.User);

            if (string.IsNullOrEmpty(userId))
            {
                return View(new List<NotePage>());
            }

            var pages = await _noteRepository.GetAllAsync(userId);

            var recentPages = pages
                .OrderByDescending(notePage => notePage.Id)
                .Take(5)
                .ToList();

            return View(recentPages);
        }
    }
}
