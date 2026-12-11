using System;
using System.Collections.Generic;
using SYBO.Subway.AssetManagement;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class AddressableCurrencyVisuals : BaseCurrencyVisuals
	{
		private const string MenuItem = "AddressableCurrencyVisuals";

		[SerializeField]
		private string _iconAddressFormat;

		[SerializeField]
		private CurrencyVisualAddressType _addressType;

		[SerializeField]
		private List<AddressableCurrencyPackVisuals> _packs;

		private AbstractAssetLoader<Sprite> _assetLoader;

		private Sprite _currentIcon;

		private Action<CurrencyType> _onAssetsRefreshedCallback;

		private bool _isDone;

		public override Sprite Icon => null;

		public override int PackCount => 0;

		public override void PreloadAssets(Action<CurrencyType> onDone)
		{
		}

		public override void CleanupAssets()
		{
		}

		private void ReloadAssets()
		{
		}

		private void HandleIconLoadedSuccess(Sprite sprite)
		{
		}

		private void HandleIconLoadedFailure()
		{
		}

		private void HandleCurrencyPackLoaded(bool success)
		{
		}

		private void NotifyDone()
		{
		}

		private bool IsComplete()
		{
			return false;
		}

		protected override BaseCurrencyPackVisuals GetPack(int index)
		{
			return null;
		}

		private static string GetVisualAddress(CurrencyVisualAddressType addressType, string addressFormat)
		{
			return null;
		}
	}
}
