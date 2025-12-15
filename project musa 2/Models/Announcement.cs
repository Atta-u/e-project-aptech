using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_musa_2.Models
{
    public class Announcement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Content { get; set; }

        public DateTime PostedAt { get; set; } = DateTime.Now;

        // Foreign Key
        public int PostedById { get; set; }
        [ForeignKey("PostedById")]
        public User PostedBy { get; set; }
    }
}
