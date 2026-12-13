namespace Payments;

// A closed class can only be derived from inside this assembly.
public closed class PaymentResult(string orderId)
{
    public string OrderId { get; } = orderId;
}

public sealed class Approved(string orderId, string authorizationCode) : PaymentResult(orderId)
{
    public string AuthorizationCode { get; } = authorizationCode;
}

public sealed class Declined(string orderId, string reason) : PaymentResult(orderId)
{
    public string Reason { get; } = reason;
}

public sealed class RequiresReview(string orderId) : PaymentResult(orderId);
