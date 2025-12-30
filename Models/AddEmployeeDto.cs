namespace WebAPI_Practice.Models
{
    public class AddEmployeeDto
    {
        public Guid ID { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public string? Phone { get; set; }
        public decimal Salary { get; set; }
    }
}
