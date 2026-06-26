namespace Hotel.DTOs
{
    public class ReturnGuestDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public List<StuffDetails>? Stuffs { get; set; }

        public RoomDetails? Room { get; set; }
    }

    public class StuffDetails
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public int DepartmentId { get; set; }

    }

    public class RoomDetails
    {
        public int Id { get; set; }

        public string RoomNumber { get; set; }

        public string Type { get; set; }


    }
}
