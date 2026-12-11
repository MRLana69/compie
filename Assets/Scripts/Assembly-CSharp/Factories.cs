using System;
using SYBO.Components.Utilities;
using SYBO.Subway.Info;
using UnityEngine;

public class Factories : SingletonMonoBehaviour<Factories>
{
	[Serializable]
	private class AssetBundleMapping
	{
		[Serializable]
		public class StringArray
		{
			public string[] Strings;
		}

		[HideInInspector]
		public string CharacterTypeName;

		private Characters.CharacterId? _parsedId;

		[SerializeField]
		private string _serializedCharacter;

		public string[] DefaultAssetBundleNames;

		public StringArray[] OutfitAssetBundleNames;

		public Characters.CharacterId characterId
		{
			get
			{
				return Characters.CharacterId.slick;
			}
			set
			{
			}
		}

		public string[] GetAllAssetBundleNames()
		{
			return null;
		}

		public string[] GetAssetBundleNamesForOutfit(int outfit, bool includeIdles)
		{
			return null;
		}
	}

	[SerializeField]
	private AssetBundleMapping[] _assetBundleMappings;

	public Action OnLateUpdate;

	public AssetBundleFactory<CharacterCustomizationBundle> CharacterCustomizationBundle { get; private set; }

	public AssetBundleFactory<CharacterIdlesBundle> CharacterIdlesBundle { get; private set; }

	public AssetBundleFactory<CharacterAssetsBundle> CharacterAssetsBundle { get; private set; }

	public AssetBundleFactory<Material> MaterialFactory { get; private set; }

	public AssetBundleFactory<Texture2D> TextureFactory { get; private set; }

	protected override void SubclassInitialize()
	{
	}

	private void LateUpdate()
	{
	}

	public bool IsAssetBundleInUse(string assetBundleName)
	{
		return false;
	}

	public string[] GetReferencedAssetBundleNames(Characters.CharacterId characterId)
	{
		return null;
	}

	public string[] GetReferencedAssetBundleNames(Characters.CharacterId characterId, int theme, bool includeIdles)
	{
		return null;
	}
}
