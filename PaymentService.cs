using EventEaseSystem.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Stripe;
using System.Threading.Tasks;

namespace EventEaseSystem.Services
{
    public interface IPaymentService
    {
        Task<string> CreatePaymentIntentAsync(decimal amount, string currency);
        Task<PaymentIntent> ConfirmPaymentAsync(string paymentIntentId, string paymentMethodId);
        Task<PaymentIntent> CancelPaymentAsync(string paymentIntentId);
    }

    public class PaymentService : IPaymentService
    {
        private readonly ILogger<PaymentService> _logger;
        private readonly PaymentSettings _paymentSettings;

        public PaymentService(ILogger<PaymentService> logger, IOptions<PaymentSettings> paymentSettings)
        {
            _logger = logger;
            _paymentSettings = paymentSettings.Value;
            StripeConfiguration.ApiKey = _paymentSettings.SecretKey;
        }

        public async Task<string> CreatePaymentIntentAsync(decimal amount, string currency)
        {
            try
            {
                var options = new PaymentIntentCreateOptions
                {
                    Amount = Convert.ToInt64(amount * 100), 
                    Currency = currency.ToLower(),
                    PaymentMethodTypes = new List<string> { "card" },
                };

                var service = new PaymentIntentService();
                var paymentIntent = await service.CreateAsync(options);
                return paymentIntent.ClientSecret;
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Failed to create payment intent");
                throw new InvalidOperationException("Failed to create payment intent", ex);
            }
        }

        public async Task<PaymentIntent> ConfirmPaymentAsync(string paymentIntentId, string paymentMethodId)
        {
            try
            {
                var service = new PaymentIntentService();
                var updateOptions = new PaymentIntentUpdateOptions
                {
                    PaymentMethod = paymentMethodId,
                };

                var intent = await service.UpdateAsync(paymentIntentId, updateOptions);
                var confirmOptions = new PaymentIntentConfirmOptions();
                return await service.ConfirmAsync(paymentIntentId, confirmOptions);
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Failed to confirm payment");
                throw new InvalidOperationException("Failed to confirm payment", ex);
            }
        }

        public async Task<PaymentIntent> CancelPaymentAsync(string paymentIntentId)
        {
            try
            {
                var service = new PaymentIntentService();
                var cancelOptions = new PaymentIntentCancelOptions();
                return await service.CancelAsync(paymentIntentId, cancelOptions);
            }
            catch (StripeException ex)
            {
                _logger.LogError(ex, "Failed to cancel payment");
                throw new InvalidOperationException("Failed to cancel payment", ex);
            }
        }
    }
}
