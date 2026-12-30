using VisionOptica.Model;

namespace VisionOptica.Services.PaymentOptionsServices
{
    public interface IPaymentOptionsService
    {
        Task InitializeAsync();
        Task<IEnumerable<PaymentOption>> GetPaymentOptionsAsync();
        Task<IEnumerable<PaymentOption>> GetPaymentOptionsByServiceOrderIDAsync(int orderNumberId);
        Task<int> CreatePaymentOptionAsync(PaymentOption paymentOption);
    }
}
