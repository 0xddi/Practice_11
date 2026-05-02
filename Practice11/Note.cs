namespace Practice11;

public class Note
{
    public int Id { get; set; }
    public required string Text { get; set; }
    public required DateTimeOffset CreatedAt { get; set; }
    
    public User User { get; set; } = null!;
    
    public int UserId { get; set; }
}