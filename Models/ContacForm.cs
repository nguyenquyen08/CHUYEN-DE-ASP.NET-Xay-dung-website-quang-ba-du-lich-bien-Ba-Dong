using System.ComponentModel.DataAnnotations;

namespace bienbadong.Models
{
    public class ContactForm
    {
        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        public string FullName { get; set; } = "";

        [Required, EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; } = "";

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string Phone { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập nội dung")]
        public string Message { get; set; } = "";
    }
}
