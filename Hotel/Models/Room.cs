namespace Hotel.Models
{
    public class Room//dev
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; }

        public string Type { get; set; }


        public int GuestId { get; set; }

        public Guest? Guest { get; set; }
    }
}
