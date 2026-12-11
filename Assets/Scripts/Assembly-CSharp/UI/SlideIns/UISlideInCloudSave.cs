using Cloud.Internal;
using UI.Generic;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.SlideIns
{
	public class UISlideInCloudSave : UISlideIn
	{
		[SerializeField]
		protected UILabel _topLine;

		[SerializeField]
		protected UILabel _bottomLine;

		[SerializeField]
		protected HorizontalLayout _layout;

		[SerializeField]
		protected UISprite _icon;

		[SerializeField]
		protected UISprite _accentIcon;

		[SerializeField]
		protected FitSpriteToWidget _fitter;

		protected SlideIn _payload;

		public override void SetupSlideIn(SlideIn slideIn)
		{
		}

		private void SetupSlideIn(CloudSaveState state)
		{
		}

		protected virtual void SetupBasic()
		{
		}

		protected virtual void SetupSpecific(CloudSaveState state)
		{
		}

		private void SetupOk()
		{
		}

		private void SetupError()
		{
		}

		private void SetupConflict()
		{
		}

		private void SetupDisconnected()
		{
		}
	}
}
