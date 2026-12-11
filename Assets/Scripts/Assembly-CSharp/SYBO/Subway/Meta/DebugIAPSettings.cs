using System.Net;
using UnityEngine.Purchasing;

namespace SYBO.Subway.Meta
{
	public class DebugIAPSettings
	{
		public bool TriggerInitializationFailure;

		public InitializationFailureReason InitializationFailureReason;

		public int InitializationDelay;

		public bool TriggerPurchaseFailure;

		public PurchaseFailureReason PurchaseFailureReason;

		public int PurchaseDelay;

		public bool TriggerValidateFailure;

		public HttpStatusCode ValidationFailureCode;

		public int ValidationDelay;

		public DebugIAPRestoreType RestoreType;

		public string[] IAPsToRestore;

		public bool Deferred;

		public string[] DeferredIAPIds;

		public int DeferredDelay;
	}
}
