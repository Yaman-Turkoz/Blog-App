#nullable disable
using APP.Models;
using CORE.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

// Adapted from Custom MVC Template.

namespace MVC.Controllers
{
    [Authorize]
    public class BlogsController : Controller
    {
        private readonly IService<BlogRequest, BlogResponse> _blogService;
        private readonly IService<TagRequest, TagResponse> _tagService;
        private readonly IService<UserRequest, UserResponse> _userService;

        public BlogsController(
            IService<BlogRequest, BlogResponse> blogService,
            IService<TagRequest, TagResponse> tagService,
            IService<UserRequest, UserResponse> userService
        )
        {
            _blogService = blogService;
            _tagService = tagService;
            _userService = userService;
        }

        private void SetViewData()
        {
            ViewData["UserId"] = new SelectList(_userService.List(), "Id", "UserName");
            ViewBag.TagIds = new MultiSelectList(_tagService.List(), "Id", "Name");
        }

        private void SetTempData(string message, string key = "Message")
        {
            TempData[key] = message;
        }

        [AllowAnonymous]
        public IActionResult Index()
        {
            var list = _blogService.List();
            return View(list); // return response collection as model to the Index view
        }

        public IActionResult Details(int id)
        {
            var item = _blogService.Single(id);
            if (item is null)
                return NotFound();
            return View(item); // return response item as model to the Details view
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(); // return Create view with no model
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Create(BlogRequest blog)
        {
            if (ModelState.IsValid) // check data annotation validation errors in the request
            {
                var response = _blogService.Add(blog);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
                    return RedirectToAction(nameof(Details), new { id = response.Id }); // redirect to Details action with id parameter as response.Id route value
                }
                ModelState.AddModelError("", response.Message); // to display service error message in the validation summary of the view
            }
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(blog); // return request as model to the Create view
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var item = _blogService.Edit(id);
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            if (item is null)
                return NotFound();
            return View(item); // return request as model to the Edit view
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Edit(BlogRequest blog)
        {
            if (ModelState.IsValid) // check data annotation validation errors in the request
            {
                var response = _blogService.Update(blog);
                if (response.IsSuccessful)
                {
                    SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
                    return RedirectToAction(nameof(Details), new { id = response.Id }); // redirect to Details action with id parameter as response.Id route value
                }
                ModelState.AddModelError("", response.Message); // to display service error message in the validation summary of the view
            }
            SetViewData(); // set ViewData dictionary to carry extra data other than the model to the view
            return View(blog); // return request as model to the Edit view
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var item = _blogService.Single(id);
            if (item is null)
                return NotFound();
            return View(item); // return response item as model to the Delete view
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ValidateAntiForgeryToken, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var response = _blogService.Remove(id);
            SetTempData(response.Message); // set TempData dictionary to carry the message to the redirected action's view
            return RedirectToAction(nameof(Index)); // redirect to the Index action
        }
    }
}