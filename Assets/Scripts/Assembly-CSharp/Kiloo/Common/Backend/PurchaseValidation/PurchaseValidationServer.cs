using System;
using System.Collections;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.PurchaseValidation
{
	public sealed class PurchaseValidationServer : IPurchaseValidationServer
	{
		[UsedImplicitly]
		private class ApiPurchaseValidationResponse : IPurchaseValidationResult
		{
			public ReceiptStatus receiptStatus { get; set; }

			public string purchaseToken { get; set; }

			public Error error { get; set; }
		}

		[UsedImplicitly]
		private class ApiPurchaseValidationRequest
		{
			public string productId { get; set; }

			public string receipt { get; set; }
		}

		private const string API_POST_VALIDATE_PURCHASE = "api/v1/purchasevalidation";

		private readonly IJsonSerializer _jsonSerializer;

		[NotNull]
		public Uri baseUri { get; set; }

		public bool debug { get; set; }

		public float timeout { get; set; }

		public PurchaseValidationServer([NotNull] Uri baseUri, [NotNull] IJsonSerializer jsonSerializer, bool debug = false, float timeout = 0f)
		{
		}

		public Coroutine ValidatePurchase(PurchaseValidationRequest purchaseValidationRequest, Action<PurchaseValidationRequest> completeHandler)
		{
			return null;
		}

		private IEnumerator ValidatePurchaseCoroutine(PurchaseValidationRequest purchaseValidationRequest, Action<PurchaseValidationRequest> completeHandler)
		{
			return null;
		}
	}
}
