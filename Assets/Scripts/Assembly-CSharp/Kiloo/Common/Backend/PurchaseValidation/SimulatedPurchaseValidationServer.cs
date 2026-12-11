using System;
using UnityEngine;

namespace Kiloo.Common.Backend.PurchaseValidation
{
	public class SimulatedPurchaseValidationServer : IPurchaseValidationServer
	{
		private class Result : IPurchaseValidationResult
		{
			public ReceiptStatus receiptStatus { get; internal set; }

			public string purchaseToken { get; internal set; }

			public Error error { get; internal set; }
		}

		public Coroutine ValidatePurchase(PurchaseValidationRequest purchaseValidationRequest, Action<PurchaseValidationRequest> completeHandler)
		{
			return null;
		}
	}
}
