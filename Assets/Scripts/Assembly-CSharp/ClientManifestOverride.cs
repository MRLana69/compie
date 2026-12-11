using System;
using System.Collections.Generic;
using SYBO.Tower;
using UnityEngine;

[Serializable]
public class ClientManifestOverride
{
	[SerializeField]
	private string _game;

	[SerializeField]
	private string _secret;

	[SerializeField]
	private string _version;

	[SerializeField]
	private string _platform;

	[SerializeField]
	private string _lifecycle;

	[SerializeField]
	private string _gameData;

	[SerializeField]
	private string _experiment;

	[SerializeField]
	private string _assetBundle;

	public string Game => null;

	public string Secret => null;

	public string Version => null;

	public string Platform => null;

	public string Lifecycle => null;

	public string GameData => null;

	public string AssetBundle => null;

	public string Experiment => null;

	public bool IsEnabled => false;

	public ClientManifestOverride()
	{
	}

	public ClientManifestOverride(MutableClientManifestOverride other)
	{
	}

	public static string Apply(string a, string b)
	{
		return null;
	}

	public static ManifestLifecycle Apply(string a, ManifestLifecycle b)
	{
		return ManifestLifecycle.unknown;
	}

	public static Dictionary<string, string> Apply(Dictionary<string, string> a, Dictionary<string, string> b)
	{
		return null;
	}
}
