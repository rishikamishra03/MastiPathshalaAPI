using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models
{
    [Table("Badges")]
    [Index(nameof(Name), IsUnique = true)]
    public class Badge
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [MaxLength(512)]
        public string? IconUrl { get; set; }

        public string? CriteriaJson { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}
