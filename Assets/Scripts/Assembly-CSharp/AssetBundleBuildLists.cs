using System;
using System.Collections.Generic;
using SYBO.Subway.Info;
using UnityEngine;

public class AssetBundleBuildLists : MonoBehaviour
{
	[Serializable]
	public class BuildListEntry
	{
		[HideInInspector]
		public string Name;

		[SerializeField]
		private string _serializedCharacter;

		private Characters.CharacterId? _parsedId;

		public CharacterAssetsBundle CharacterAssets;

		public CharacterIdlesBundle CharacterIdles;

		public CharacterCustomizationBundle[] CharacterCustomizationAssets;

		public Texture2D[] CharacterTextures;

		public Characters.CharacterId characterId => Characters.CharacterId.slick;

		public string[] GetDefaultAssetBundleNames()
		{
			return null;
		}

		public string[] GetOutfitAssetBundleNames(int outfit)
		{
			return null;
		}

		private void TryAdd(UnityEngine.Object[] objs, List<string> list)
		{
		}

		private void TryAdd(string bundleName, List<string> list)
		{
		}
	}

	public BuildListEntry[] CharacterEntries;
}
