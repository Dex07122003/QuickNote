using QuickNote.BUS;
using QuickNote.DTO;

namespace QuickNote.Pages;

public partial class HomePage : ContentPage
{
    private readonly NoteController controller = new();

    private NoteInfo? selectedNote;

    public HomePage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadData();
    }

    private void LoadData()
    {
        var currentNotes = controller.GetAll();

        if (currentNotes == null || !currentNotes.Any())
        {
            var fakeNotes = QuickNote.Services.DataGenerator.GenerateRandomNotes(15);

            foreach (var note in fakeNotes)
            {
                controller.Insert(new NoteInfo
                {
                    Title = note.Title,
                    Category = note.Category,
                    Content = note.Content,
                    Reminder = note.ReminderTime,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now,
                    IsDeleted = false
                });
            }

            currentNotes = controller.GetAll();
        }

        // Danh sách ghi chú
        noteList.ItemsSource = currentNotes;

        // ===== THÊM DÒNG NÀY =====
        categoryList.ItemsSource = controller.GetCategories();

        selectedNote = null;
    }

    private async void Add_Clicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AddNotePage());
    }

    private void Refresh_Clicked(object? sender, EventArgs e)
    {
        LoadData();
    }

    private void noteList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count > 0)
        {
            selectedNote = e.CurrentSelection[0] as NoteInfo;
        }
        else
        {
            selectedNote = null;
        }
    }

    private async void Edit_Clicked(object? sender, EventArgs e)
    {
        if (selectedNote == null)
        {
            await DisplayAlert("Thông báo", "Hãy chọn một ghi chú.", "OK");
            return;
        }

        await Navigation.PushAsync(new EditNotePage(selectedNote.Id));
    }

    private async void Delete_Clicked(object? sender, EventArgs e)
    {
        if (selectedNote == null)
        {
            await DisplayAlert("Thông báo", "Hãy chọn một ghi chú.", "OK");
            return;
        }

        bool yes = await DisplayAlert(
            "Xác nhận",
            $"Bạn có muốn xóa \"{selectedNote.Title}\" không?",
            "Có",
            "Không");

        if (!yes)
            return;

        bool ok = controller.Delete(selectedNote.Id);

        if (ok)
        {
            await DisplayAlert("Thành công", "Đã xóa ghi chú.", "OK");
            LoadData();
        }
        else
        {
            await DisplayAlert("Lỗi", "Không thể xóa ghi chú.", "OK");
        }
    }

    private async void Share_Clicked(object? sender, EventArgs e)
    {
        if (selectedNote == null)
        {
            await DisplayAlert(
                "Thông báo",
                "Hãy chọn một ghi chú.",
                "OK");
            return;
        }

        await Navigation.PushAsync(
            new SharePage(selectedNote.Id));
    }
}