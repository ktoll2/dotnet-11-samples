using Payments;

// This lives in a different assembly from PaymentResult, so the compiler rejects it:
// error CS9382: 'Chargeback': cannot use a closed type 'PaymentResult' from another assembly as a base type.
public sealed class Chargeback(string orderId) : PaymentResult(orderId);
