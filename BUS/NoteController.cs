using QuickNote.DAL;
using QuickNote.DTO;

namespace QuickNote.BUS;

public class NoteController
{
    private readonly NoteData data = new();

    public List<NoteInfo> GetAll()
    {
        return data.GetAll();
    }

    public bool Insert(NoteInfo note)
    {
        return data.Insert(note);
    }

    public bool Update(NoteInfo note)
    {
        return data.Update(note);
    }

    public bool Delete(int id)
    {
        return data.Delete(id);
    }

    public NoteInfo? GetById(int id)
    {
        return data.GetById(id);
    }
}