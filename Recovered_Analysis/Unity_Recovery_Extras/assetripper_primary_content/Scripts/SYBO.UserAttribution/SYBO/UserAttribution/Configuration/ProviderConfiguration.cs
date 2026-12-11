using UnityEngine;

namespace SYBO.UserAttribution.Configuration;

public abstract class ProviderConfiguration : ScriptableObject
{
	private static ProviderConfiguration _activeConfiguration;

	[SerializeField]
	private bool _debug;

	[SerializeField]
	private string _eventsPrefix;

	public static ProviderConfiguration ActiveConfiguration => null;

	public bool Debug
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public string EventsPrefix
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	private static ProviderConfiguration LoadConfigurationFromResources()
	{
		return null;
	}
}
