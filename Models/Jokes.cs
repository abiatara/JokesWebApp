namespace JokesWebApp.Models;

public class Jokes
{
    public int Id { get; set; }
    public string JokeQuestion { get; set; } = string.Empty;
    public string JokeAnswer { get; set; } = string.Empty;
    public int Likes { get; set; }
    public int Dislikes { get; set; }

    public List<JokeComment> Comments { get; set; } = new();
}   