namespace Robokassa.NET.Models;

public class RobokassaSignatureRequest(
    decimal totalAmount,
    int invoiceId,
    bool isTest,
    string? ipAddress = null,
    RobokassaReceiptRequest? receipt = null,
    CustomShpParameters? shpParameters = null)
{
    public decimal TotalAmount { get; private set; } = totalAmount;
    public int InvoiceId { get; private set; } = invoiceId;
    public string? IpAddress { get; private set; } = ipAddress;
    public RobokassaReceiptRequest? Receipt { get; private set; } = receipt;
    public CustomShpParameters? ShpParameters { get; private set; } = shpParameters;
    public bool IsTest { get; } = isTest;
}

public class RobokassaInvoiceRequest(
    decimal totalAmount,
    int invoiceId,
    string? ipAddress,
    string? email,
    string culture,
    string description,
    bool isTest,
    RobokassaReceiptRequest? receipt = null,
    CustomShpParameters? shpParameters = null)
    : RobokassaSignatureRequest(totalAmount, invoiceId, isTest, ipAddress, receipt, shpParameters)
{
    public string? Email { get; private set; } = email;
    public string Culture { get; private set; } = culture;
    public string Description { get; private set; } = description;
}