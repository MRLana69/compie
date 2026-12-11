using System;
using UnityEngine;

public class KindlePurchaseProviderCallbackListener : MonoBehaviour
{
	private Action<string> _onProductRequestSuccessful;

	private Action<string> _onProductRequestFailed;

	private Action _onRestoreFinished;

	private Action _onRestoreFailed;

	private Action _onRestoreFinishedNothingToRestore;

	private Action<string> _onRestoreSuccessful;

	private Action<string> _onPurchaseSuccessful;

	private Action<string> _onPurchaseFailedInvalidId;

	private Action<string> _onPurchaseFailed;

	private Action<string> _onPurchaseRefunded;

	public void Setup(Action<string> onProductRequestSuccessful, Action<string> onProductRequestFailed, Action onRestoreFinished, Action onRestoreFailed, Action onRestoreFinishedNothingToRestore, Action<string> onRestoreSuccessful, Action<string> onPurchaseSuccessful, Action<string> onPurchaseFailedInvalidId, Action<string> onPurchaseFailed, Action<string> onPurchaseRefunded)
	{
	}

	public void ProductRequestSuccessful(string message)
	{
	}

	public void ProductRequestFailed(string message)
	{
	}

	public void ProductRestoredSuccessfully(string message)
	{
	}

	public void ProductRestoreFinished(string empty)
	{
	}

	public void ProductRestoreFinishedButNothingHasBeenRestored(string empty)
	{
	}

	public void ProductRestoreFailed(string empty)
	{
	}

	public void ProductPurchasedSuccessfully(string message)
	{
	}

	public void ProductPurchaseInvalidId(string message)
	{
	}

	public void ProductPurchaseFailed(string message)
	{
	}

	public void ProductRefunded(string message)
	{
	}

	private void FireEventWithMessage(Action<string> handler, string message)
	{
	}

	private void FireEmptyEvent(Action handler)
	{
	}
}
