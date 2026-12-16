namespace MiniPayLab.Shared;

/// <summary>
/// Canonical service names shared across HTTP tracing and LogAi telemetry.
/// </summary>
public static class ServiceNames
{
    public const string CheckoutApi = "Checkout.Api";
    public const string InventoryApi = "Inventory.Api";
    public const string PaymentGatewayApi = "PaymentGateway.Api";
    public const string MockBankApi = "MockBank.Api";
    public const string PaymentWorker = "Payment.Worker";
}
