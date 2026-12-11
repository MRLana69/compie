using JetBrains.Annotations;
using UnityEngine;

namespace UI.DoubleCoinsVideo
{
	public class DoubleCoinsVideoButton : DoubleCoinsVideo
	{
		[SerializeField]
		private UISprite _bigFill;

		[SerializeField]
		private UISprite _smallFill;

		[SerializeField]
		private UISprite _bigOverlay;

		[SerializeField]
		private UISprite _smallOverlay;

		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subtitle;

		public override void Setup(DoubleCoinsVideoPayload payload)
		{
		}

		private void SetupBasic()
		{
		}

		public override void SetCoinVisualValue(int coinValue)
		{
		}

		[UsedImplicitly]
		private void OnClick()
		{
		}
	}
}
