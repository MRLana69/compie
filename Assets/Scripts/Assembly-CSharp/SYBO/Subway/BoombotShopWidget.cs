using System;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoombotShopWidget : ShopWidget
	{
		[SerializeField]
		private CharacterRenderImage _characterRenderImage;

		private CharactersManager CharactersController => null;

		private CharacterOutfitIdentifier CharacterID => default;

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
