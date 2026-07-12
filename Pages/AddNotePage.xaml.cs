using QuickNote.BUS;
using QuickNote.DTO;

namespace QuickNote.Pages;

public partial class AddNotePage : ContentPage
{
    private readonly NoteController controller = new();

    public AddNotePage()
    {
        InitializeComponent();
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        try
        {
            NoteInfo note = new NoteInfo
            {
                Title = txtTitle.Text ?? "",
                Category = txtCategory.Text ?? "",
                Content = txtContent.Text ?? "",
                Reminder = (dateReminder.Date ?? DateTime.Now)
    .Add(timeReminder.Time ?? TimeSpan.Zero)
            };

            bool result = controller.Insert(note);

            if (result)
            {
                await DisplayAlert("Thành công",
                    "Đã lưu ghi chú",
                    "OK");

                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlert("Lỗi",
                    "Không thể lưu ghi chú",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Lỗi", ex.Message, "OK");
        }
    }
}