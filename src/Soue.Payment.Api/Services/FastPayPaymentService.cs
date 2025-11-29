using System.Text.Json.Serialization;
using Soue.Payment.Api.Interfaces;
using Soue.Payment.Api.RequestModels;
using Soue.Payment.Domain.Models;
namespace Soue.Payment.Api.Services
{
    public sealed class FastPayPaymentService(HttpClient httpClient, IConfiguration configuration) : IPaymentServices
    {
        public decimal MinimumAmount => 0;

        public decimal CalculateFee(decimal amount)
        {
            return amount * 0.0349m;
        }
#pragma warning disable CA1812 // Avoid uninstantiated internal classes
        private sealed class FastPayApiResponse
        {
            [JsonPropertyName("id")]
            public required string Id { get; set; }
            [JsonPropertyName("status")]
            public required string Status { get; set; }
            [JsonPropertyName("status_detail")]
            public required string Detail { get; set; }
        }
#pragma warning restore CA1812 // Avoid uninstantiated internal classes
        public async Task<PaymentModel> ProcessPaymentAsync(PaymentRequestModel paymentRequestModel, CancellationToken cancellationToken)
        {
            Uri uri = configuration.GetValue<Uri>("FastPayUrl") ?? throw new InvalidOperationException("FastPayUrl is not configured.");
            var requestBody = new
            {
                transaction_amount = paymentRequestModel.Amount,
                currency = paymentRequestModel.Currency,
                payer = new { email = paymentRequestModel.Email },
                installments = 1,
                description = "Compra via FastPay"
            };
            using var content = JsonContent.Create(requestBody);
            using HttpRequestMessage request = new(HttpMethod.Post, uri)
            {
                Content = content
            };
            using var response = await httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            var paymentResponse = await response.Content.ReadFromJsonAsync<FastPayApiResponse>(cancellationToken: cancellationToken).ConfigureAwait(false);
            if (paymentResponse == null)
            {
                throw new InvalidOperationException("FastPay API returned an invalid response.");
            }
            var fee = CalculateFee(paymentRequestModel.Amount);
            return new PaymentModel
            {
                ExternalId = paymentResponse.Id,
                Status = paymentResponse.Status,
                Provider = "FastPay",
                GrossAmount = paymentRequestModel.Amount,
                Fee = fee,
            };
        }
    }
}