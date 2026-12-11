using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveProgressCell : MonoBehaviour
	{
		public class CloudSaveProgressCellPayload
		{
			public string iconName;

			public string text;

			public bool isImprovement;

			public bool showBackground;

			public int backgroundWidth;

			public int contentLeftOffset;

			public int backgroundHeight;
		}

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private UISprite _improvementIcon;

		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private Layout _contentLayout;

		[SerializeField]
		private FitSpriteToWidget _iconFitter;

		public void SetupCell(CloudSaveProgressCellPayload payload)
		{
		}

		private void SetAsMultiplier()
		{
		}

		private void SetAsHighscore()
		{
		}

		private void SetAsKeys()
		{
		}

		private void SetAsUpgrades()
		{
		}

		private void SetAsAwards()
		{
		}

		private void SetAsCharacters()
		{
		}

		private void SetAsBoards()
		{
		}

		private void SetAsOutfits()
		{
		}

		private void SetAsBoardThemes()
		{
		}

		private void SetAsLastModifiedTime()
		{
		}
	}
}
