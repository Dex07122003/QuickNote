using MySqlConnector;
using QuickNote.DTO;

namespace QuickNote.DAL;

public class NoteData
{
    // ===========================
    // Lấy toàn bộ ghi chú
    // ===========================
    public List<NoteInfo> GetAll()
    {
        List<NoteInfo> list = new();

        using var conn = DataProvider.GetConnection();
        conn.Open();

        string sql = @"SELECT *
                       FROM notes
                       WHERE is_deleted=0
                       ORDER BY updated_at DESC";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new NoteInfo
            {
                Id = Convert.ToInt32(reader["id"]),
                Category = reader["category"].ToString() ?? "",
                Title = reader["title"].ToString() ?? "",
                Content = reader["content"].ToString() ?? "",
                Reminder = Convert.ToDateTime(reader["reminder"]),
                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                UpdatedAt = Convert.ToDateTime(reader["updated_at"]),
                IsDeleted = Convert.ToBoolean(reader["is_deleted"])
            });
        }

        return list;
    }

    // ===========================
    // Lấy 1 ghi chú
    // ===========================
    public NoteInfo? GetById(int id)
    {
        using var conn = DataProvider.GetConnection();
        conn.Open();

        string sql = "SELECT * FROM notes WHERE id=@id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new NoteInfo
            {
                Id = Convert.ToInt32(reader["id"]),
                Category = reader["category"].ToString() ?? "",
                Title = reader["title"].ToString() ?? "",
                Content = reader["content"].ToString() ?? "",
                Reminder = Convert.ToDateTime(reader["reminder"]),
                CreatedAt = Convert.ToDateTime(reader["created_at"]),
                UpdatedAt = Convert.ToDateTime(reader["updated_at"]),
                IsDeleted = Convert.ToBoolean(reader["is_deleted"])
            };
        }

        return null;
    }

    // ===========================
    // Thêm ghi chú
    // ===========================
    public bool Insert(NoteInfo note)
    {
        using var conn = DataProvider.GetConnection();

        conn.Open();

        string sql = @"INSERT INTO notes
        (
            category,
            title,
            content,
            reminder
        )
        VALUES
        (
            @category,
            @title,
            @content,
            @reminder
        )";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@category", note.Category);
        cmd.Parameters.AddWithValue("@title", note.Title);
        cmd.Parameters.AddWithValue("@content", note.Content);
        cmd.Parameters.AddWithValue("@reminder", note.Reminder);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ===========================
    // Sửa ghi chú
    // ===========================
    public bool Update(NoteInfo note)
    {
        using var conn = DataProvider.GetConnection();

        conn.Open();

        string sql = @"UPDATE notes
                       SET
                       category=@category,
                       title=@title,
                       content=@content,
                       reminder=@reminder
                       WHERE id=@id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", note.Id);
        cmd.Parameters.AddWithValue("@category", note.Category);
        cmd.Parameters.AddWithValue("@title", note.Title);
        cmd.Parameters.AddWithValue("@content", note.Content);
        cmd.Parameters.AddWithValue("@reminder", note.Reminder);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ===========================
    // Xóa mềm
    // ===========================
    public bool Delete(int id)
    {
        using var conn = DataProvider.GetConnection();

        conn.Open();

        string sql = @"UPDATE notes
                       SET is_deleted=1
                       WHERE id=@id";

        using var cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@id", id);

        return cmd.ExecuteNonQuery() > 0;
    }

    // ===========================
    // Lấy danh mục và số lượng
    // ===========================
    public List<CategoryInfo> GetCategories()
    {
        List<CategoryInfo> list = new();

        using var conn = DataProvider.GetConnection();
        conn.Open();

        string sql = @"
        SELECT
            category,
            COUNT(*) AS total
        FROM notes
        WHERE is_deleted = 0
        GROUP BY category
        ORDER BY category ASC";

        using var cmd = new MySqlCommand(sql, conn);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new CategoryInfo
            {
                Category = reader["category"].ToString() ?? "",
                Total = Convert.ToInt32(reader["total"])
            });
        }

        return list;
    }
}