using System.ComponentModel.DataAnnotations;

namespace TelegramExpenseBot.Models
{
    public class Expense
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public long UserId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Category { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public string Description { get; set; }
    }
}