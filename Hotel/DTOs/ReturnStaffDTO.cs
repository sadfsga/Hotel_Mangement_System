namespace Hotel.DTOs
{
    public class ReturnStaffDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public DepartmentDetailsDTO? Department { get; set; }
    }

    public class DepartmentDetailsDTO
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

    }
}
