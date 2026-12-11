using System.Collections;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MainMenuFTUE_Slice : BaseMainMenuSlice
	{
		private Coroutine _nextFrameCheckCoroutine;

		protected override void Awake()
		{
		}

		private void OnProfileMerged(ProfileModel model)
		{
		}

		public override void PrepareShow()
		{
		}

		private IEnumerator OnNextFrameCheck()
		{
			return null;
		}

		private void TryToShowPendingRedeemCodes()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
