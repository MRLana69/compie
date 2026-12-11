using SYBO.Common;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	public class BaseCharacterDisplay : CacheBehavior
	{
		[SerializeField]
		protected OutfitVisualMode _purpose;

		private AbstractAssetLoaderGroup _assetLoader;

		private string[] _cachedArray;

		private string _loadedCharacterId;

		private OutfitVisualMode[] _additionalPurposes;

		public bool EnableFallback;

		public AssetLoadingStatus LoadingStatus { get; private set; }

		public void SetLoadingPurpose(OutfitVisualMode purpose, params OutfitVisualMode[] additionalPurposes)
		{
		}

		protected void Load(string characterId, string outfitId)
		{
		}

		protected void Load(string characterId, string[] outfitIds)
		{
		}

		protected OutfitBaseConfig GetLoadedOutfit(string outfitId)
		{
			return null;
		}

		private void OnAssetsLoadedInternal()
		{
		}

		private void OnAssetsFailureInternal()
		{
		}

		protected virtual void OnAssetsLoaded(OutfitBaseConfig[] outfits)
		{
		}

		protected virtual void OnAssetsFailed()
		{
		}

		public bool IsFullyLoaded()
		{
			return false;
		}

		protected void Clean()
		{
		}
	}
}
