using project_musa_2.Models;
using System.Linq;

namespace project_musa_2.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            context.Database.EnsureCreated();

            // Check if any users exist
            if (context.Users.Any())
                return; // DB has been seeded

            // Create default Admin
            var admin = new User
            {
                Name = "Admin",
                Email = "admin@mysite.com",
                PasswordHash = User.HashPassword("Admin@123"),
                Role = "Admin"
            };

            // Create default regular User
            var user = new User
            {
                Name = "Default User",
                Email = "user@mysite.com",
                PasswordHash = User.HashPassword("User@123"),
                Role = "User"
            };

            // Add users to DB
            context.Users.Add(admin);
            context.Users.Add(user);
            context.SaveChanges();
        }
    }
}
