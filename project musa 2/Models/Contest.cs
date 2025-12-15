using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace project_musa_2.Models
{
    public class Contest
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation Property
        public ICollection<ContestSubmission> ContestSubmissions { get; set; }
    }
}
