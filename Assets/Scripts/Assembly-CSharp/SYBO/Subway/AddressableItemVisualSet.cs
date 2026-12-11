using System;
using SYBO.Subway.AssetManagement;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class AddressableItemVisualSet : IItemVisualSet
	{
		[SerializeField]
		protected string _iconAddressFormat;

		[SerializeField]
		protected string _menuModelAddressFormat;

		private AbstractAssetLoaderGroup _assetLoader;

		private Sprite _currentIcon;

		private GameObject _currentMenuModel;

		private Action<bool> _onDoneLoading;

		private string _currentIconAddress;

		private string _currentMenuModelAddress;

		public Sprite Icon => null;

		public GameObject MenuModel => null;

		public bool IsComplete => false;

		public virtual string GetCurrentMenuAddress(string modelId = null)
		{
			return null;
		}

		public virtual string GetCurrentIconAddress(string iconId = null)
		{
			return null;
		}

		public void ReloadAssets(Action<bool> onDoneLoading)
		{
		}

		private void HandleIconLoadedSuccess()
		{
		}

		private void HandleIconLoadedFailure()
		{
		}

		public void CleanupAssets()
		{
		}
	}
}
