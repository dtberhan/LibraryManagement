using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models
{
    public class Penality
    {
        [Key]
        public int PenalityId { get; set; }
        public decimal AmountPerDay { get; set; } 
        public decimal MaxPending {  get; set; }
        public decimal MaxPolice { get; set; }
    }
}
