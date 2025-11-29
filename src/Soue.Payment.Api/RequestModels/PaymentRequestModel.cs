using System.ComponentModel.DataAnnotations;

namespace Soue.Payment.Api.RequestModels
{
    public sealed class PaymentRequestModel
    {
        [Required]
        public decimal Amount { get; set; }
        [Required]
        public required string Currency { get; set; }
        [Required, EmailAddress]
        public required string Email { get; set; }
    }
}