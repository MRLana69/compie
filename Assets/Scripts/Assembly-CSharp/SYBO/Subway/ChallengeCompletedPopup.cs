using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class ChallengeCompletedPopup : Slice
	{
		[SerializeField]
		private ImageLoader _mainImageLoader;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private ChallengeTravelWidget _challengeTravelWidget;

		private ChallengeInstanceData _challengeInstance;

		private string _previousViewId;

		public override void PrepareShow()
		{
		}

		private void Populate()
		{
		}
	}
}
