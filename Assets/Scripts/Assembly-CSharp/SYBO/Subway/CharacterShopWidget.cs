using System;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterShopWidget : ProductShopWidget
	{
		[SerializeField]
		private CharacterRenderImage _characterRenderImage;

		private CharacterOutfitIdentifier _currentCharacter;

		protected override bool IsAlreadyOwned => false;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		protected override void BuildProduct()
		{
		}

		public override void CleanupElement()
		{
		}
	}
}
