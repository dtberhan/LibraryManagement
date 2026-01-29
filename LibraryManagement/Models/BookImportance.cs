using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LibraryManagement.Models
{
    public class BookImportance
    {
        [Key]
        public int RegisterId { get; set; } 
        public int BookListId { get; set; } 
        public int StudentId { get; set; } 
        public DateOnly Registered {  get; set; } 
        public bool Status { get; set; }
    }
}
