using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class StudentPenality
    {
        [Key]
        public int StudentPenalityId { get; set; }
        public int BorrowId { get; set; }
        public decimal Amount { get; set; }
    }
}
