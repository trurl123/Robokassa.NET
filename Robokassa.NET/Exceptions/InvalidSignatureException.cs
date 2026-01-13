namespace Robokassa.NET.Exceptions
{
    public class InvalidSignatureException(string? expectedSignature, string invalidSignature) 
        : RobokassaBaseException($"Signature validation error. expected: {expectedSignature}, but was: {invalidSignature}");
}