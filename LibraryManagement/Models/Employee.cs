using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Employee
    {
        [Key]

        public int EmployeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName {  get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public int DepId { get; set; }
        public bool Active { get; set; }
    }
}
