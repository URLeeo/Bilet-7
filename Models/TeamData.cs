using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Primitives;

namespace Bilet_7.Models;

public class TeamData
{
    public int Id { get; set; }
    [Required, MaxLength(255)]
    public string Name { get; set; }
    [Required, MaxLength(255)]
    public string WorkRole { get; set; }
    [Required]
    public string ImageUrl { get; set; }
}
