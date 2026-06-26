using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    public class AddDepartmentDTO
    {
        [Required(ErrorMessage = "name is Required")]
        [MaxLength(50, ErrorMessage = "Max length 50")]
        public string Name { get; set; }

        public string? Description { get; set; }

    }
}
