using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace MastiPatshalaAPI.Models;

[Table("Children")]
[Index(nameof(ParentId))]
public class Child
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int ParentId { get; set; }

    [Required, MaxLength(255)]
    public string Nickname { get; set; } = null!;

    public DateTime? DateOfBirth { get; set; }

    [MaxLength(512)]
    public string? AvatarUrl { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    [Required]
    public DateTime UpdatedAt { get; set; }

    [ForeignKey(nameof(UserId))]
    public virtual User User { get; set; } = null!;

    [ForeignKey(nameof(ParentId))]
    public virtual User Parent { get; set; } = null!;

    public virtual ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();
    public virtual ICollection<Progress> ProgressRecords { get; set; } = new List<Progress>();
    public virtual ICollection<GameScore> GameScores { get; set; } = new List<GameScore>();
}

