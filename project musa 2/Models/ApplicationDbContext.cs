using Microsoft.EntityFrameworkCore;
using project_musa_2.Models;
using System.Collections.Generic;

namespace project_musa_2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets for all models
        public DbSet<User> Users { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Tip> Tips { get; set; }
        public DbSet<Contest> Contests { get; set; }
        public DbSet<ContestSubmission> ContestSubmissions { get; set; }
        public DbSet<Announcement> Announcements { get; set; }
        public DbSet<Feedback> Feedbacks { get; set; }
    }
}
