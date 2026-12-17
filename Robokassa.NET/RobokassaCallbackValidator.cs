using System;
using System.Buffers;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using Robokassa.NET.Exceptions;

namespace Robokassa.NET
{
    public class RobokassaCallbackValidator(RobokassaOptions options) : IRobokassaPaymentValidator
    {
        public void CheckResult(
            string? sumString,
            int invId,
            string? signatureValue,
            bool fromBrowser,
            bool isTest,
            params KeyValuePair<string, string>[] shpParams)
        {
            if (invId <= 0 || string.IsNullOrWhiteSpace(sumString))
                throw new InvalidCallbackRequest();

            var password = isTest
                ? fromBrowser ? options.TestPassword1 : options.TestPassword2
                : fromBrowser ? options.Password1 : options.Password2;
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidCallbackRequest();

            Span<byte> receivedHash = stackalloc byte[16];
            if (signatureValue?.Length != receivedHash.Length * 2 ||
                Convert.FromHexString(signatureValue.AsSpan(), receivedHash, out _, out _) != OperationStatus.Done)
                throw new InvalidSignatureException();

            var signatureInput = $"{sumString}:{invId.ToString(CultureInfo.InvariantCulture)}:{password}";
            if (shpParams.Length > 0)
                signatureInput += ":" + string.Join(":", shpParams.OrderBy(x => x.Key, StringComparer.Ordinal)
                    .Select(x => $"{x.Key}={x.Value}"));

            var expectedHash = Convert.FromHexString(Md5HashService.GenerateMd5Hash(signatureInput));
            if (!CryptographicOperations.FixedTimeEquals(receivedHash, expectedHash))
                throw new InvalidSignatureException();
        }
    }
}
