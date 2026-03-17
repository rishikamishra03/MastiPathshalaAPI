using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models
{
    [Table("Rewards")]
    [Index(nameof(Name), IsUnique = true)]
    public class Reward
    {
        [Key]
        public Guid Id { get; set; }

        [Required, MaxLength(255)]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        public int Points { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }
    }
}
