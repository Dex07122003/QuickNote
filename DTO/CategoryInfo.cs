namespace QuickNote.DTO;

public class CategoryInfo
{
    public string Category { get; set; } = "";

    public int Total { get; set; }

    public string DisplayName
    {
        get
        {
            return $"📁 {Category} ({Total})";
        }
    }
}