using System.ComponentModel.DataAnnotations;

namespace JokesWebApp.Models;

public class JokeComment
{
    public int Id { get; set; }
    public int JokeId { get; set; }
    public Joke Joke { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Text { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
