using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Soue.Payment.Api.Interfaces;
using Soue.Payment.Api.RequestModels;
using Soue.Payment.Domain.Data;

namespace Soue.Payment.Api.Controllers
{
    [ApiController]
    [Consumes("application/json")]
    [Produces("application/json")]
    [Route("api/[controller]")]
    public sealed class PaymentController(IEnumerable<IPaymentServices> paymentServices, PaymentContext paymentContext) : ControllerBase
    {
        private IPaymentServices GetPaymentService(decimal amount)
        {
            return paymentServices.OrderByDescending(s => s.MinimumAmount).First(s => amount >= s.MinimumAmount);
        }
        private IPaymentServices GetBackupPaymentService(IPaymentServices primaryService)
        {
            return paymentServices.First(s => s != primaryService);
        }
        [HttpPost("real")]
        public async Task<IActionResult> RealPaymentServiceAsync([FromBody, Required] PaymentRequestModel requestModel, CancellationToken cancellationToken)
        {
            var primaryService = GetPaymentService(requestModel.Amount);
#pragma warning disable CA1031 // Do not catch general exception types
            try
            {
                var response = await primaryService.ProcessPaymentAsync(requestModel, cancellationToken).ConfigureAwait(false);
                await paymentContext.Payments.AddAsync(response, cancellationToken).ConfigureAwait(false);
                await paymentContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return Ok(response);
            }
            catch
            {
                var backupService = GetBackupPaymentService(primaryService);
                var response = await backupService.ProcessPaymentAsync(requestModel, cancellationToken).ConfigureAwait(false);
                await paymentContext.Payments.AddAsync(response, cancellationToken).ConfigureAwait(false);
                await paymentContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return Ok(response);
            }
        }
        [HttpPost("test")]
        public async Task<IActionResult> TestPaymentServiceAsync([FromBody, Required] PaymentRequestModel requestModel, CancellationToken cancellationToken)
        {
            var primaryService = GetPaymentService(requestModel.Amount);
            HashSet<IPaymentServices> servicesTried = [primaryService];
            try
            {
                var response = await primaryService.ProcessPaymentAsync(requestModel, cancellationToken).ConfigureAwait(false);
                await paymentContext.Payments.AddAsync(response, cancellationToken).ConfigureAwait(false);
                await paymentContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                return Ok(response);
            }
            catch
            {
                foreach (var service in paymentServices)
                {
                    if (servicesTried.Contains(service))
                    {
                        continue;
                    }
                    servicesTried.Add(service);
                    try
                    {
                        var response = await service.ProcessPaymentAsync(requestModel, cancellationToken).ConfigureAwait(false);
                        await paymentContext.Payments.AddAsync(response, cancellationToken).ConfigureAwait(false);
                        await paymentContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                        return Ok(response);
                    }
                    catch
                    {
                        // Try next service
                    }
                }
                return StatusCode(500, "All payment services failed to process the payment.");
            }
#pragma warning restore CA1031 // Do not catch general exception types
        }
    }
}