using System.Collections.Generic;
using InApp;

public static class StoreABManager
{
	public enum StoreOrigin
	{
		Store = 0,
		StorePopup = 1
	}

	private static string _coinStackID;

	private static string _lastKnownTestGroup;

	private static bool _storeNeedRefresh;

	private static bool _popupNeedRefresh;

	public static bool StoreNeedsRefresh(StoreOrigin origin)
	{
		return false;
	}

	private static bool TestGroupChanged()
	{
		return false;
	}

	public static InAppData.BundleTier GetBundleTier(InAppData.BundleTier lastBundleTier)
	{
		return InAppData.BundleTier.None;
	}

	public static string GetBundleLabel(InAppItemModel currentBundle)
	{
		return null;
	}

	public static void VerifyCoinList(List<InAppItemModel> coinList)
	{
	}

	public static void VerifyCoinList(List<KeyValuePair<string, InAppItemModel>> coinList)
	{
	}

	private static string GetTestGroup()
	{
		return null;
	}
}
