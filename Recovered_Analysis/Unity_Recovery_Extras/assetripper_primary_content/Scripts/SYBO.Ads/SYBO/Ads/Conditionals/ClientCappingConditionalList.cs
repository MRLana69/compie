using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Ads.Conditionals;

public class ClientCappingConditionalList : ScriptableObject
{
	public enum AdUnit
	{
		RewardedAd = 0,
		Interstitial = 1
	}

	[SerializeField]
	private List<PlacementConditionalEntry> _placementConditionals;

	[SerializeField]
	private List<ClientCappingConditional> _rewardedAdConditionals;

	[SerializeField]
	private List<ClientCappingConditional> _interstitialConditionals;

	private ClientCappingConditional ConditionalForPlacement(string placement)
	{
		return null;
	}

	public bool IsPlacementCapped(AdUnit adUnit, string placementName)
	{
		return false;
	}

	public bool ContainsEntryForPlacement(string placementName)
	{
		return false;
	}

	public bool ContainsEntryForAdUnit(AdUnit unit, string conditionalTypeName)
	{
		return false;
	}
}
