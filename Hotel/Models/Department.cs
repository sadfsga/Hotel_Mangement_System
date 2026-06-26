using System.Numerics;

namespace Hotel.Models
{
    public class Department//dep
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string? Description { get; set; }

        public ICollection<Staff>? Staffs { get; set; } = new List<Staff>();
    }
}
