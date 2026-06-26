using System.ComponentModel.DataAnnotations;

namespace Hotel.DTOs
{
    public class AddGuestDTO
    {
        [Required(ErrorMessage = "Name is Required")]
        [MaxLength(100, ErrorMessage = "Max Length is 100")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Emial is Required")]
        [EmailAddress(ErrorMessage = "you add invalid email")]
        public string Email { get; set; }

        public List<int>? StuffsId { get; set; }

        public AddRoomDetailsDTO? Room { get; set; }
    }

    public class AddRoomDetailsDTO
    {
        [Required(ErrorMessage = "Room is Required")]


        public string RoomNumber { get; set; }
 [MaxLength(ErrorMessage = "Max Length is 50")]
        [Required(ErrorMessage = "Type is Required")]
        public string Type { get; set; }

    }
}
