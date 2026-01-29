using System.ComponentModel.DataAnnotations;


namespace LibraryManagement.Models
{
    public class BookBorrow
    {
        [Key]
        public int BorrowId { get; set; }
        public int BookListId { get; set; }
        public int StudentId { get; set; }
        public DateOnly DateBorrowed { get; set; }
        public DateOnly ReturnExpected {  get; set; } 
        public DateOnly Returnpublic {  get; set; } 
        public bool isStudentLetter { get; set; }
    }
}
