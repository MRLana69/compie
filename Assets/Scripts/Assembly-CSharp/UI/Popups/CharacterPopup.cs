using System.Collections;
using SYBO.Subway.Info;
using UnityEngine;

namespace UI.Popups
{
	public class CharacterPopup : UIPopup
	{
		private CharacterModel _characterModel;

		private bool _characterHidden;

		private UIModelController uiModelController => null;

		protected void SetCharacter(Characters.CharacterId character, Vector2? offsetFromAnchor = null, Vector3? rotationOffset = null, float scale = 19f, bool posing = false, AnimationClip pose = null, bool useSpecialAsset = true)
		{
		}

		public void HideCharacter()
		{
		}

		public void ShowCharacter()
		{
		}

		private IEnumerator AnimateCharacterModelCoroutine()
		{
			return null;
		}

		protected virtual void OnDisable()
		{
		}
	}
}
