using System;
using UnityEngine;

namespace SYBO.Ads.Conditionals;

[Serializable]
public class PlacementConditionalEntry
{
	[SerializeField]
	private string _placementName;

	[SerializeField]
	private ClientCappingConditional _conditional;

	public string PlacementName => null;

	public ClientCappingConditional Conditional => null;

	public PlacementConditionalEntry()
	{
	}

	public PlacementConditionalEntry(string placement, ClientCappingConditional conditional)
	{
	}
}
