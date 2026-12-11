using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class Theme : ScriptableObject
{
	[Serializable]
	public class Group
	{
		public string Name;

		public Entry[] Entries;
	}

	[Serializable]
	public class Entry
	{
		public ThemedAssetType Type;

		public bool InheritParentAssets;

		public ThemedAsset[] Prefabs;
	}

	[SerializeField]
	private Theme _parent;

	[SerializeField]
	private Entry[] _parentOverride;

	[SerializeField]
	private Group[] _groups;

	private readonly Dictionary<ThemedAssetType, ThemedAsset[]> _cache;

	public Group[] Groups => null;

	public Theme Parent => null;

	public IEnumerable<KeyValuePair<ThemedAssetType, ThemedAsset[]>> Entries => null;

	private void OnEnable()
	{
	}

	public ThemedAsset[] RequestAssets(ThemedAssetType type)
	{
		return null;
	}

	public void RefreshCache()
	{
	}

	private void RefreshCacheRecursive(Theme theme, Dictionary<ThemedAssetType, ThemedAsset[]> cache, int depth)
	{
	}

	private ThemedAsset[] VerifyAssets(ThemedAssetType type, ThemedAsset[] prefabs, Theme theme)
	{
		return null;
	}

	public List<Group> GetOverridenParentGroups()
	{
		return null;
	}

	public void SaveParentOverrideList(Group[] groups)
	{
	}
}
