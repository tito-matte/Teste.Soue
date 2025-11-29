using System.Text.Json.Serialization;
using Soue.Payment.Api.Interfaces;
using Soue.Payment.Api.RequestModels;
using Soue.Payment.Domain.Models;
namespace Soue.Payment.Api.Services
{
    public sealed class SecurePayPaymentService(HttpClient httpClient, IConfiguration configuration) : IPaymentServices
    {
        public decimal MinimumAmount => 100;

        public decimal CalculateFee(decimal amount)
        {
            return (amount * 0.0299m) + 0.40m;
        }
#pragma warning disable CA1812 // Avoid uninstantiated internal classes
        private sealed class SecurePayApiResponse
        {
            [JsonPropertyName("transaction_id")]
            public required string Id { get; set; }
            [JsonPropertyName("result")]
            public required string Status { get; set; }
            [JsonPropertyName("description")]
            public required string Detail { get; set; }
        }
#pragma warning restore CA1812 // Avoid uninstantiated internal classes
        public async Task<PaymentModel> ProcessPaymentAsync(PaymentRequestModel paymentRequestModel, CancellationToken cancellationToken)
        {
            Uri uri = configuration.GetValue<Uri>("SecurePayUrl") ?? throw new InvalidOperationException("SecurePayUrl is not configured.");
            var now = DateOnly.FromDateTime(DateTime.UtcNow);
            var requestBody = new
            {
                amount_cents = (int)(paymentRequestModel.Amount * 100m),
                currency_code = paymentRequestModel.Currency,
                client_reference = $"ORD-{now:yyyyMMdd}",
                customer_email = paymentRequestModel.Email
            };
            using var content = JsonContent.Create(requestBody);
            using HttpRequestMessage request = new(HttpMethod.Post, uri)
            {
                Content = content
            };
            using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var paymentResponse = await response.Content.ReadFromJsonAsync<SecurePayApiResponse>(cancellationToken: cancellationToken).ConfigureAwait(false);
            if (paymentResponse == null)
            {
                throw new InvalidOperationException("SecurePay API returned an invalid response.");
            }
            var fee = CalculateFee(paymentRequestModel.Amount);
            return new PaymentModel
            {
                ExternalId = paymentResponse.Id,
                Status = paymentResponse.Status,
                Provider = "SecurePay",
                GrossAmount = paymentRequestModel.Amount,
                Fee = fee,
            };

        }
    }
}