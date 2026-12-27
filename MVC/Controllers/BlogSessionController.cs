using APP.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MVC.Controllers
{
    /// <summary>
    /// Controller for managing temporary blogs session data
    /// for authenticated users.
    /// Provides actions to view, add, remove and clear temporary
    /// blogs session data.
    /// </summary>
    [Authorize]
    // Only authenticated users can execute this controller's actions.
    public class BlogSessionController : Controller
    {
        // Constructor injection of the concrete BlogSessionService instance.
        private readonly BlogSessionService _blogSessionService;

        public BlogSessionController(BlogSessionService blogSessionService)
        {
            _blogSessionService = blogSessionService;
        }

        /// <summary>
        /// Displays the temporary blogs for the current authenticated user.
        /// </summary>
        /// <returns>Index view using the temporary blog list model.</returns>
        public IActionResult Index() => View(_blogSessionService.Get());

        /// <summary>
        /// Clears all temporary blogs for the current authenticated user.
        /// Sets a message and redirects to the Index action.
        /// </summary>
        /// <returns>Redirection to the Index action.</returns>
        public IActionResult Clear()
        {
            _blogSessionService.Clear();
            TempData["Message"] = "All temporary blogs cleared.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Removes a specific blog from the temporary blogs for the
        /// authenticated user.
        /// Sets a message and redirects to the Index action.
        /// </summary>
        /// <param name="blogId">The blog ID of the blog to remove.</param>
        /// <returns>Redirection to the Index action.</returns>
        public IActionResult Remove(int blogId)
        {
            _blogSessionService.Remove(blogId);
            TempData["Message"] = "Temporary blog removed.";
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Adds a specific blog to the temporary blogs for the authenticated user.
        /// Sets a message and redirects to the Index action
        /// of the Blogs controller.
        /// </summary>
        /// <param name="blogId">The blog ID of the blog to add.</param>
        /// <returns>Redirection to the Blogs controller Index action.</returns>
        public IActionResult Add(int blogId)
        {
            _blogSessionService.Add(blogId);
            TempData["Message"] = "Temporary blog added.";
            return RedirectToAction("Index", "Blogs");
        }
    }
}
