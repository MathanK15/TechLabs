using DI_OneService_MultiImpl.Models;

namespace DI_OneService_MultiImpl.Services
{
    public class CreditCardService : IPaymentService
    {
        public string ProcessPayment(decimal amount)
        {
            // Simulate processing via Credit Card
            return $"Processed Credit Card payment of {amount:C}";
        }
    }
}
