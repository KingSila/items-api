namespace ItemsApi.Models;

public class Item
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public bool Done { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
