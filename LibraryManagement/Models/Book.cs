using System.ComponentModel.DataAnnotations;


namespace LibraryManagement.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; } 
        public string  Title { get; set; }
        public string  Type { get; set; }
        public string  Importance { get; set; } 
        public int Quantity { get; set; } 
        public int LimitToSell { get; set; } 
        public bool Available { get; set; }
    }
}
