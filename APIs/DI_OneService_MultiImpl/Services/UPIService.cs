using DI_OneService_MultiImpl.Models;

namespace DI_OneService_MultiImpl.Services
{
    public class UPIService : IPaymentService
    {
        public string ProcessPayment(decimal amount)
        {
            // Simulate processing via UPI
            return $"Processed UPI payment of {amount:C}";
        }
    }
}
