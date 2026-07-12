using QuickNote.DAL;
using QuickNote.DTO;

namespace QuickNote.BUS;

public class NoteController
{
    private readonly NoteData data = new();

    // Lấy toàn bộ ghi chú
    public List<NoteInfo> GetAll()
    {
        return data.GetAll();
    }

    // Lấy 1 ghi chú theo ID
    public NoteInfo? GetById(int id)
    {
        return data.GetById(id);
    }

    // Thêm ghi chú
    public bool Insert(NoteInfo note)
    {
        return data.Insert(note);
    }

    // Cập nhật ghi chú
    public bool Update(NoteInfo note)
    {
        return data.Update(note);
    }

    // Xóa mềm
    public bool Delete(int id)
    {
        return data.Delete(id);
    }

    // (Chuẩn bị cho menu danh mục bên trái)
    public List<CategoryInfo> GetCategories()
    {
        return data.GetCategories();
    }
}