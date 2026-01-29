using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class BookList
    {
        [Key]
        public int BookId { get; set; }
        public int BookListId { get; set; }
        public decimal Price { get; set; }
        public string Status { get; set; }
        public string Source { get; set; }
    }
}
