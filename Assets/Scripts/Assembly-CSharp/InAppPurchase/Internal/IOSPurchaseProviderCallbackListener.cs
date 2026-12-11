using System;
using JetBrains.Annotations;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class IOSPurchaseProviderCallbackListener : MonoBehaviour
	{
		private Action<string> _onProductRequestSuccessful;

		private Action _onProductRequestFailed;

		private Action<string> _onPurchasePurchased;

		private Action<string> _onPurchaseRestored;

		private Action<string> _onPurchaseFailed;

		private Action<string> _onRestoreFinished;

		public void Setup(Action<string> onProductRequestSuccessful, Action onProductRequestFailed, Action<string> onPurchasePurchased, Action<string> onPurchaseRestored, Action<string> onPurchaseFailed, Action<string> onRestoreFinished)
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_ProductRequestSuccessful(string message)
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_ProductRequestFailed()
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_PurchasePurchased(string message)
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_PurchaseRestored(string message)
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_PurchaseFailed(string message)
		{
		}

		[UsedImplicitly]
		private void IOSPurchaseProvider_RestoreFinished(string message)
		{
		}

		private void FireEventWithMessage(Action<string> handler, string message)
		{
		}

		private void FireEmptyEvent(Action handler)
		{
		}
	}
}
