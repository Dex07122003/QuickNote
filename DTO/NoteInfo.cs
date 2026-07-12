namespace QuickNote.DTO;

public class NoteInfo
{
    public int Id { get; set; }

    public string Category { get; set; } = "";

    public string Title { get; set; } = "";

    public string Content { get; set; } = "";

    public DateTime Reminder { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}