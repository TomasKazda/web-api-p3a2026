namespace WebApi1.Models
{
    //data model databázového objektu
    public sealed class TodoItem
    {
        public int Id { get; set; }

        public required string Title { get; set; }
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        public DateTimeOffset? CompletedAt { get; set; }    
    }
}
