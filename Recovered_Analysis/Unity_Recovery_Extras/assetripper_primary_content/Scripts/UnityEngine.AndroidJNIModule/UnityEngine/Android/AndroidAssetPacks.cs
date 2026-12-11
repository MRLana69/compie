using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UnityEngine.Android;

public static class AndroidAssetPacks
{
	private class AssetPackManagerDownloadStatusCallback : AndroidJavaProxy
	{
		private Action<AndroidAssetPackInfo> m_Callback;

		private string[] m_AssetPacks;

		[Preserve]
		private void onStatusUpdate(string assetPackName, int assetPackStatus, long assetPackSize, long assetPackBytesDownloaded, int assetPackTransferProgress, int assetPackErrorCode)
		{
		}
	}

	private class AssetPackManagerMobileDataConfirmationCallback : AndroidJavaProxy
	{
		private Action<AndroidAssetPackUseMobileDataRequestResult> m_Callback;

		[Preserve]
		private void onMobileDataConfirmationResult(bool allowed)
		{
		}
	}

	private class AssetPackManagerStatusQueryCallback : AndroidJavaProxy
	{
		private Action<ulong, AndroidAssetPackState[]> m_Callback;

		private List<string> m_AssetPackNames;

		private List<AndroidAssetPackState> m_States;

		private long m_Size;

		[Preserve]
		private void onStatusResult(long totalBytes, string[] assetPackNames, int[] assetPackStatuses, int[] assetPackErrorCodes)
		{
		}
	}

	private static AndroidJavaObject s_JavaPlayAssetDeliveryWrapper;

	private static bool s_ApiMissing;

	private static AndroidJavaObject GetAssetPackManager()
	{
		return null;
	}
}
