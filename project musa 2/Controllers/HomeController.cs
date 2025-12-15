using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using project_musa_2.Data;
using project_musa_2.Models;
using System.Linq;

namespace project_musa_2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Home Page
        public IActionResult Index()
        {
            return View();
        }

        // Privacy Page
        public IActionResult Privacy()
        {
            return View();
        }

        // Login Page (GET)
        public IActionResult Login()
        {
            return View("Account/Login");
        }

        // Login POST
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Please enter both email and password.";
                return View("Account/Login");
            }

            // Fully qualify the User model class to avoid conflict with Controller.User
            var hashedPassword = project_musa_2.Models.User.HashPassword(password);

            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.PasswordHash == hashedPassword);

            if (user != null)
            {
                // Store session info
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserRole", user.Role);

                // Redirect based on role
                if (user.Role == "Admin")
                    return RedirectToAction("Dashboard", "Admin");
                else
                    return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid email or password.";
            return View("Account/Login");
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }

        // Recipes Pages
        public IActionResult RecipesIndex()
        {
            return View("Recipes/Index");
        }

        public IActionResult FreeRecipes()
        {
            return View("Recipes/Free");
        }

        public IActionResult RecipeDetails()
        {
            return View("Recipes/Details");
        }

        public IActionResult CreateRecipe()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login");

            return View("Recipes/Create");
        }

        // Tips Pages
        public IActionResult CreateTip()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role))
                return RedirectToAction("Login");

            return View("Tips/Create");
        }

        // Contest Page
        public IActionResult Contest()
        {
            return View("Contest/Index");
        }

        // Announcements Page
        public IActionResult Announcements()
        {
            return View("Announcement/Index");
        }

        // Feedback Page
        public IActionResult Feedback()
        {
            return View("Feedback/Create");
        }

        // FAQ Page
        public IActionResult Faq()
        {
            return View("Faq/Index");
        }

        // Error Page
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
