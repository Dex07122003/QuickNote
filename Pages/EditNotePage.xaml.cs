using QuickNote.BUS;
using QuickNote.DTO;

namespace QuickNote.Pages;

public partial class EditNotePage : ContentPage
{
    private readonly NoteController controller = new();
    private NoteInfo? note;

    public EditNotePage()
    {
        InitializeComponent();
    }

    public EditNotePage(int id)
    {
        InitializeComponent();
        LoadNote(id);
    }

    private void LoadNote(int id)
    {
        note = controller.GetById(id);

        if (note == null)
            return;

        txtTitle.Text = note.Title;
        txtCategory.Text = note.Category;
        txtContent.Text = note.Content;

        dateReminder.Date = note.Reminder;
        timeReminder.Time = note.Reminder.TimeOfDay;
    }

    private async void Update_Clicked(object? sender, EventArgs e)
    {
        if (note == null)
        {
            await DisplayAlert("Thông báo", "Không tìm thấy ghi chú.", "OK");
            return;
        }

        note.Title = txtTitle.Text ?? "";
        note.Category = txtCategory.Text ?? "";
        note.Content = txtContent.Text ?? "";

        DateTime reminder = DateTime.Now;

        try
        {
            DateTime date = Convert.ToDateTime(dateReminder.Date);
            TimeSpan time = TimeSpan.Zero;

            if (timeReminder.Time != null)
                time = (TimeSpan)timeReminder.Time;

            reminder = date.Add(time);
        }
        catch
        {
            reminder = DateTime.Now;
        }

        note.Reminder = reminder;

        bool ok = controller.Update(note);

        if (ok)
        {
            await DisplayAlert("Thành công", "Đã cập nhật ghi chú.", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Lỗi", "Không thể cập nhật.", "OK");
        }
    }
}