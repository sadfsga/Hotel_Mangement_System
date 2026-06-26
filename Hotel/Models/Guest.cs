using System.Numerics;

namespace Hotel.Models
{
    public class Guest//pat
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }
        public ICollection<Staff>? Staffs { get; set; } = new HashSet<Staff>();

        public Room? Room { get; set; }
    }
}
