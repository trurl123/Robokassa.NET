namespace Robokassa.NET;

internal class StringsFromRequest(string? customFieldsLine, string amountStr, string invoiceIdStr, string? receiptEncodedJson, string? ipAddress)
{
    public string? CustomFieldsLine { get; private set; } = customFieldsLine;
    public string AmountStr { get; private set; } = amountStr;
    public string InvoiceIdStr { get; private set; } = invoiceIdStr;
    public string? ReceiptEncodedJson { get; private set; } = receiptEncodedJson;
    public string? IpAddress { get; } = ipAddress;
}