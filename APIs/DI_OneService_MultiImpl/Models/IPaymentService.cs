namespace DI_OneService_MultiImpl.Models
{
    public interface IPaymentService
    {
        /// <summary>
        /// Processes the payment for the specified amount.
        /// </summary>
        /// <param name="amount"></param>
        /// <returns></returns>
        string ProcessPayment(decimal amount);
    }

}
