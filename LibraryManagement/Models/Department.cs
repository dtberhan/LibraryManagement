using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Department
    {
        [Key]
        public int DepId { get; set; }

        public string Name { get; set; }
    }
}
