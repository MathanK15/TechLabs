/// <summary>
/// Represents the supported payment methods within the application.
/// </summary>
/// <remarks>
/// Use this enum to specify which payment mechanism should be used for a transaction.
/// </remarks>
public enum PaymentType
{
    /// <summary>
    /// Unified Payments Interface (UPI) payment method.
    /// </summary>
    UPI,

    /// <summary>
    /// Payment made using a credit card.
    /// </summary>
    CreditCard
}