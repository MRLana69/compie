using System;
using UnityEngine;

namespace InAppPurchase.Internal
{
	public class AndroidPurchaseProviderCallbackListener : MonoBehaviour
	{
		private Action _onInitSuccessful;

		private Action _onInitFailed;

		private Action<string> _onProductRequestSuccessful;

		private Action _onProductRequestFailed;

		private Action<string> _onPurchasePurchased;

		private Action<string> _onPurchaseRestored;

		private Action<string> _onPurchaseRefunded;

		private Action<string> _onPurchaseFailed;

		private Action<string> _onRestoreFinished;

		private Action<string> _onConsumeFinished;

		public void Setup(Action onInitSuccessful, Action onInitFailed, Action<string> onProductRequestSuccessful, Action onProductRequestFailed, Action<string> onPurchasePurchased, Action<string> onPurchaseRestored, Action<string> onPurchaseRefunded, Action<string> onPurchaseFailed, Action<string> onRestoreFinished, Action<string> onConsumeFinished)
		{
		}

		private void AndroidPurchaseProvider_InitSuccessful(string notUsed)
		{
		}

		private void AndroidPurchaseProvider_InitFailed(string notUsed)
		{
		}

		private void AndroidPurchaseProvider_ProductRequestSuccessful(string message)
		{
		}

		private void AndroidPurchaseProvider_ProductRequestFailed(string notUsed)
		{
		}

		private void AndroidPurchaseProvider_PurchasePurchased(string message)
		{
		}

		private void AndroidPurchaseProvider_PurchaseRestored(string message)
		{
		}

		private void AndroidPurchaseProvider_PurchaseRefunded(string message)
		{
		}

		private void AndroidPurchaseProvider_PurchaseFailed(string message)
		{
		}

		private void AndroidPurchaseProvider_RestoreFinished(string message)
		{
		}

		private void AndroidPurchaseProvider_ConsumeFinished(string message)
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
