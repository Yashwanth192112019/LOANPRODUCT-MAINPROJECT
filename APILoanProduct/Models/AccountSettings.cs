using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APILoanProduct.Models
{
    public class AccountSettings
    {
        [Key]
        public int settingId {  get; set; }
        [Required]
        public int MinimumAgeRequirement { get; set; }
        [Required]
        public int MaximumAgeRequirement { get; set; }

        public string ProductId { get; set; }
        [ForeignKey("ProductId")]
        public LoanProduct LoanProduct { get; set; }
    }
}
