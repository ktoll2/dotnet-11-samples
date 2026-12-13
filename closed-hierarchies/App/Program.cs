using Payments;

static string ToUserMessage(PaymentResult result) => result switch
{
    Approved a => $"Order {a.OrderId} paid, authorization {a.AuthorizationCode}",
    Declined d => $"Order {d.OrderId} declined: {d.Reason}",
#if !OMIT_REVIEW_CASE
    RequiresReview r => $"Order {r.OrderId} is waiting for manual review",
#endif
};

PaymentResult[] results =
[
    new Approved("A-100", "X7F2"),
    new Declined("A-101", "insufficient funds"),
    new RequiresReview("A-102"),
];

foreach (PaymentResult result in results)
{
    Console.WriteLine(ToUserMessage(result));
}
