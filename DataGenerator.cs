using System;
using System.Collections.Generic;

namespace QuickNote.Services;

public class NoteModel
{
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime ReminderTime { get; set; }
    public string Content { get; set; } = string.Empty;
}

public static class DataGenerator
{
    private static readonly Random _random = new Random();

    // Danh sách mẫu để kết hợp ngẫu nhiên
    private static readonly List<string> Categories = new()
    {
        "Học tập", "Dự án", "Công việc", "Sức khỏe", "Đời sống", "Giải trí"
    };

    private static readonly List<(string Title, string Content, string Category)> Templates = new()
    {
        ("Báo cáo tiến độ Website CarePlus", "Kiểm tra lại luồng gửi mail thông báo và fix bug giao diện trang tin tức y tế.", "Dự án"),
        ("Tập Gym - Ngày tập Ngực & Vai", "Tập trung các bài Bench Press, Shoulder Press. Nhớ giãn cơ kỹ sau khi tập xong.", "Sức khỏe"),
        ("Ôn tập từ vựng Tiếng Anh B1", "Luyện 30 từ vựng chủ đề Giao tiếp và làm 1 bài đọc hiểu Preparation.", "Học tập"),
        ("Phỏng vấn vị trí Backend Developer", "Chuẩn bị CV, kiến thức về OOP, .NET Core và các dự án đã làm.", "Công việc"),
        ("Mua Matcha Nhật Bản", "Ghé cửa hàng Lạc Long Quân mua loại matcha thượng hạng về pha chế.", "Đời sống"),
        ("Hẹn nộp đồ án tốt nghiệp .NET", "Hoàn thiện hệ thống điều phối vật liệu xây dựng và xuất file báo cáo bản cuối.", "Dự án"),
        ("Xem phim bom tấn Marvel", "Thư giãn cuối tuần, xem phim siêu anh hùng để xả stress trước khi đi ngủ.", "Giải trí"),
        ("Trao đổi với Mentor", "Hỏi về lộ trình học test tự động cho sinh viên sắp tốt nghiệp.", "Công việc"),
        ("Đọc sách Clean Code", "Đọc 2 chương để cải thiện tư duy viết code hệ thống sạch hơn.", "Học tập"),
        ("Kiểm tra cài đặt máy ảnh Sony A7", "Setup lại định dạng video để sửa lỗi không bấm quay phim được.", "Đời sống"),
        ("Thanh toán hóa đơn định kỳ", "Vào ví điện tử kiểm tra và đóng các khoản phí sinh hoạt hàng tháng.", "Đời sống"),
        ("Họp nhóm bàn giao Task", "Phân chia công việc làm slide thuyết trình hệ thống điều phối vật liệu.", "Dự án")
    };

    /// <summary>
    /// Hàm sinh danh sách ghi chú ngẫu nhiên
    /// </summary>
    /// <param name="count">Số lượng ghi chú muốn sinh ra</param>
    public static List<NoteModel> GenerateRandomNotes(int count)
    {
        var result = new List<NoteModel>();

        for (int i = 0; i < count; i++)
        {
            // Lấy ngẫu nhiên một template có sẵn
            var template = Templates[_random.Next(Templates.Count)];

            // Tạo thời gian hẹn ngẫu nhiên: lệch từ -2 ngày đến +5 ngày so với hiện tại
            int randomHours = _random.Next(-48, 120);
            DateTime randomTime = DateTime.Now.AddHours(randomHours);

            result.Add(new NoteModel
            {
                // Thêm chỉ số i để phân biệt tiêu đề nếu trùng lặp template
                Title = $"{template.Title} #{i + 1}",
                Category = template.Category,
                ReminderTime = randomTime,
                Content = template.Content
            });
        }

        return result;
    }
}