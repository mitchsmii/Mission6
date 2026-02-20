using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class Movies
{
    [Key]
    public int? MovieId { get; set; }
    [ForeignKey("CategoryId")]
    public Categories Categories { get; set; }
    public int? CategoryId { get; set; }
    public string? Title { get; set; }
    public int? Year { get; set; }
    public string? Director { get; set; }
    public string? Rating { get; set; }
    public bool? Edited { get; set; }
    public string? LentTo { get; set; }
    public int CopiedToPlex { get; set; }
    public string? Notes { get; set; }
    
    
}