namespace Practice11;

public class User
{
    public int Id { get; set; }
    
    public required string Name { get; set; }
    
    public List<Note> Notes { get; set; } = new();
}