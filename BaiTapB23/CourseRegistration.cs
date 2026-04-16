using System.ComponentModel.DataAnnotations;

public class CourseRegistration
{
    [Required(ErrorMessage = "Vui lòng nhập họ và tên")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không đúng định dạng")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [RegularExpression(@"^\d{10,12}$", ErrorMessage = "Số điện thoại từ 10-12 số")]
    public string PhoneNumber { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn khóa học")]
    public string SelectedCourse { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn hình thức học")]
    public string LearningMode { get; set; } // Sẽ nhận giá trị "Online" hoặc "Offline"

    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
    public DateTime? StartDate { get; set; }

    public string Notes { get; set; } // Tùy chọn

    [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn cần đồng ý với điều khoản")]
    public bool IsAgreed { get; set; }
}