namespace Hotel.Models
{
    public class Staff//doc
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string? Phone { get; set; }

        public int DepartmentId { get; set; }

        public ICollection<Guest>? Guests { get; set; } = new List<Guest>();

        public Department? Department { get; set; }
    }
}
