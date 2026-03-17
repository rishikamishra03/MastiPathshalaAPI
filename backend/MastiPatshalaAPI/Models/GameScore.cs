using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models
{
    [Table("GameScores")]
    [Index(nameof(ChildId), nameof(GameName), nameof(AchievedAt))]
    public class GameScore
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid ChildId { get; set; }

        [Required, MaxLength(255)]
        public string GameName { get; set; } = null!;

        [MaxLength(100)]
        public string? Level { get; set; }

        [Required]
        public int Score { get; set; }

        public int? MaxScore { get; set; }

        public string? MetadataJson { get; set; }

        [Required]
        public DateTime AchievedAt { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; }

        [Required]
        public DateTime UpdatedAt { get; set; }

        [ForeignKey(nameof(ChildId))]
        public virtual Child Child { get; set; } = null!;
    }
}
