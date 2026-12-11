using SYBO.Ads.Conditionals;
using UnityEngine;

namespace SYBO.Ads.Configuration;

public abstract class AdConfiguration : ScriptableObject
{
	private static AdConfiguration _activeConfiguration;

	[SerializeField]
	private ClientCappingConditionalList _clientCappingConditionalList;

	[SerializeField]
	private int _maxAdRequestRetries;

	public static AdConfiguration ActiveConfiguration => null;

	public ClientCappingConditionalList ClientCappingConditionalList => null;

	public int MaxAdRequestRetries => 0;

	private static AdConfiguration LoadConfigurationFromResources()
	{
		return null;
	}
}
