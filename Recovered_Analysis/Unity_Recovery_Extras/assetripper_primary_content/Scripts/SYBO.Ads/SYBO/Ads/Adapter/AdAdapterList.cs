using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Ads.Adapter;

public class AdAdapterList : ScriptableObject
{
	private static AdAdapterList _instance;

	[SerializeField]
	private List<AdAdapter> _adapters;

	public List<AdAdapter> Adapters => null;

	public static AdAdapterList Instance => null;

	public AdAdapter AdapterWithId(string id)
	{
		return default;
	}
}
