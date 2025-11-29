using System.ComponentModel.DataAnnotations;

namespace Soue.Payment.Domain.Models
{
    public sealed class PaymentModel
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public required string ExternalId { get; set; }
        [Required]
        public required string Status { get; set; }
        [Required]
        public required string Provider { get; set; }
        [Required]
        public decimal GrossAmount { get; set; }
        [Required]
        public decimal Fee { get; set; }
        [Required]
        public decimal NetAmount => GrossAmount - Fee;
    }
}