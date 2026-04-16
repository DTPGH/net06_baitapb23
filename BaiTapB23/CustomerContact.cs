using System.ComponentModel.DataAnnotations;

public class CustomerContact
{
    [Required(ErrorMessage = "Họ và tên là bắt buộc")]
    [MinLength(3, ErrorMessage = "Họ tên phải có ít nhất 3 ký tự")]
    public string FullName { get; set; }

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
    [RegularExpression(@"^\d{10,12}$", ErrorMessage = "Số điện thoại phải từ 10 đến 12 chữ số")]
    public string PhoneNumber { get; set; }

    [MinLength(5, ErrorMessage = "Địa chỉ phải có ít nhất 5 ký tự")]
    public string Address { get; set; } // Không có [Required] vì là tùy chọn

    [Required(ErrorMessage = "Vui lòng nhập nội dung tin nhắn")]
    [MinLength(10, ErrorMessage = "Nội dung tin nhắn quá ngắn (tối thiểu 10 ký tự)")]
    public string Message { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn một dịch vụ")]
    public string SelectedService { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "Bạn phải đồng ý với điều khoản")]
    public bool IsAgreed { get; set; }
}