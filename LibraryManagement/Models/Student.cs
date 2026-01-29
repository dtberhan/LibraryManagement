using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Student
    {
        [Key]
        public int StudentId {  get; set; }
        public string  FirstName { get; set; }
        public string  LastName { get; set; }
        public string  Email { get; set; } 
        public string  Mobile { get; set; } 
        public string  Street { get; set; } 
        public string  City { get; set; } 
        public string  State { get; set; } 
        public bool Active { get; set; } 
        public string  Description { get; set; }
    }
}
