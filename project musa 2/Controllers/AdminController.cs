using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace project_musa_2.Controllers
{
    public class AdminController : Controller
    {
        // Dashboard
        public IActionResult Dashboard()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Manage Recipes
        public IActionResult Recipes()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Manage Tips
        public IActionResult Tips()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Manage Contests
        public IActionResult Contests()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // View Contest Submissions
        public IActionResult ContestPosts()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Post Announcements
        public IActionResult Announcements()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Upload Recipe
        public IActionResult CreateRecipe()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Upload Tip
        public IActionResult CreateTip()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Home");

            return View();
        }

        // Helper method to check if current user is Admin
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin";
        }
    }
}
