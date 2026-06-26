using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    public class AddStuffDTO
    {
        [Required(ErrorMessage = "Name Is Required")]
        [MaxLength(100, ErrorMessage = "Maxlength is 100")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Name is Required")]
        [EmailAddress(ErrorMessage = "Email is invalid")]
        public string Email { get; set; }

        public string? Phone { get; set; }

        public int DepartmentId { get; set; }
    }
}
