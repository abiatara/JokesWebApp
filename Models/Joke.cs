namespace JokesWebApp.Models;

public class Joke
{
    public int Id { get; set; }
    public string JokesQuestion { get; set; } = string.Empty;
    public string JokesAnswer { get; set; } = string.Empty;
    public int Likes { get; set; }
    public int Dislikes { get; set; }

    public List<JokeComment> Comments { get; set; } = new();
}
