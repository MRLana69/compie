using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class StorePanel : TabbedPanel
	{
		[SerializeField]
		private RenderImage _renderImage;

		[SerializeField]
		private MenuCharacter _menuCharacter;

		[SerializeField]
		private RuntimeAnimatorController _decorationAnimator;

		[SerializeField]
		private string _characterBundle;

		[SerializeField]
		private string _outfitId;

		[SerializeField]
		private UnloadBehaviour _unloadCharacterBehaviour;

		protected override void OnEnable()
		{
		}

		private void OnOutfitLoadSuccess()
		{
		}

		protected override void OnDisable()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
