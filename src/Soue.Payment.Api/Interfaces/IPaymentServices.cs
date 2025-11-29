using Soue.Payment.Api.RequestModels;
using Soue.Payment.Domain.Models;

namespace Soue.Payment.Api.Interfaces
{
    public interface IPaymentServices
    {
        public decimal MinimumAmount { get; }
        public decimal CalculateFee(decimal amount);
        Task<PaymentModel> ProcessPaymentAsync(PaymentRequestModel paymentRequestModel, CancellationToken cancellationToken);
    }
}