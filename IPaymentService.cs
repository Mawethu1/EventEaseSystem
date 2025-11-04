using global::EventEaseSystem.Models;
using Stripe;

namespace EventEaseSystem.Services
{
    public interface IPaymentService
    {
        Task<PaymentIntent> CreatePaymentIntentAsync(decimal amount, string currency);
        Task<PaymentIntent> ConfirmPaymentAsync(string paymentIntentId);
        Task<PaymentIntent> CancelPaymentAsync(string paymentIntentId);
        Task<PaymentIntent> RetrievePaymentAsync(string paymentIntentId);
    }
}

