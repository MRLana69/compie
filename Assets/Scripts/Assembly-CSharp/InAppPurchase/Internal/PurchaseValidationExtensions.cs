using System;
using JetBrains.Annotations;
using Kiloo.Common.Backend;
using Kiloo.Common.Backend.PurchaseValidation;

namespace InAppPurchase.Internal
{
	internal static class PurchaseValidationExtensions
	{
		private class Result : IPurchaseValidationResult
		{
			public ReceiptStatus receiptStatus { get; internal set; }

			public string purchaseToken { get; internal set; }

			public Error error { get; internal set; }
		}

		private static bool _hasDetectedAnyInvalidPurchases;

		public static bool HasDetectedAnyInvalidPurchases(this IPurchaseValidationServer purchaseValidationServer)
		{
			return false;
		}

		public static void ValidateTransaction(this IPurchaseValidationServer purchaseValidationServer, string productId, string transactionReceiptBase64, [NotNull] Action<IPurchaseValidationResult> completeHandler)
		{
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
