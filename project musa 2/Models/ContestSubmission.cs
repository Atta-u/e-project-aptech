using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace project_musa_2.Models
{
    public class ContestSubmission
    {
        [Key]
        public int Id { get; set; }

        // Foreign Keys
        public int ContestId { get; set; }
        [ForeignKey("ContestId")]
        public Contest Contest { get; set; }

        public int ParticipantId { get; set; }
        [ForeignKey("ParticipantId")]
        public User Participant { get; set; }

        public int? RecipeId { get; set; }
        [ForeignKey("RecipeId")]
        public Recipe Recipe { get; set; }

        public int? TipId { get; set; }
        [ForeignKey("TipId")]
        public Tip Tip { get; set; }

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public string Status { get; set; } = "Pending"; // Pending / Approved / Rejected
    }
}
