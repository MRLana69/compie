using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class ConnectGameCenterPopup : UIPopup
	{
		[SerializeField]
		private UILabel _descriptionLabel;

		[SerializeField]
		private UISprite _descriptionBackground;

		[SerializeField]
		private UILabel _titleLabel;

		[SerializeField]
		private UILabel _okButtonLabel;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		private void SetLabels()
		{
		}

		public void SetColors()
		{
		}

		[UsedImplicitly]
		public void OkButtonPressed()
		{
		}
	}
}
