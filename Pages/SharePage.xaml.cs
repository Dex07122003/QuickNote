using QuickNote.BUS;
using QuickNote.DTO;
using QuickNote.Services;

namespace QuickNote.Pages;

public partial class SharePage : ContentPage
{
    private readonly MailService service = new();
    private readonly NoteController controller = new();

    private NoteInfo? note;

    // Constructor mặc định
    public SharePage()
    {
        InitializeComponent();
    }

    // Constructor nhận ID ghi chú
    public SharePage(int id)
    {
        InitializeComponent();

        note = controller.GetById(id);

        if (note != null)
        {
            lblTitle.Text = note.Title;
            lblCategory.Text = "Danh mục: " + note.Category;
            lblReminder.Text = "Nhắc: " + note.Reminder.ToString("dd/MM/yyyy HH:mm");
            txtContent.Text = note.Content;
        }
    }

    private async void Send_Clicked(object? sender, EventArgs e)
    {
        if (note == null)
        {
            await DisplayAlert("Lỗi", "Không tìm thấy ghi chú.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            await DisplayAlert("Thông báo", "Vui lòng nhập email người nhận.", "OK");
            return;
        }

        bool ok = await service.SendNoteAsync(
            txtEmail.Text,
            note.Title,
            $"Danh mục: {note.Category}\n\n" +
            $"Nội dung:\n{note.Content}\n\n" +
            $"Nhắc lúc: {note.Reminder:dd/MM/yyyy HH:mm}"
        );

        if (ok)
        {
            await DisplayAlert("Thành công", "Đã gửi ghi chú.", "OK");
            await Navigation.PopAsync();
        }
        else
        {
            await DisplayAlert("Lỗi", "Không gửi được email.", "OK");
        }
    }
}