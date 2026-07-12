using QuickNote.Services;

namespace QuickNote.Pages;

public partial class SharePage : ContentPage
{
    MailService service = new();

    public SharePage()
    {
        InitializeComponent();
    }

    private async void Send_Clicked(object sender, EventArgs e)
    {
        bool ok = await service.SendNoteAsync(
            txtEmail.Text ?? "",
            txtTitle.Text ?? "",
            txtContent.Text ?? "");

        if (ok)
            await DisplayAlert("Thành công",
                "Đã gửi mail",
                "OK");
        else
            await DisplayAlert("Lỗi",
                "Không gửi được mail",
                "OK");
    }
}