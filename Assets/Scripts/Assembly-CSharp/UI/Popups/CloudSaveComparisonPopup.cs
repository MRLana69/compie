using JetBrains.Annotations;
using UI.Generic.Layout;
using UI.Popups.CloudSaveComparisonPopupInternal;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveComparisonPopup : UIPopup
	{
		private const float SLIDEIN_DELAY = 0.5f;

		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _subline;

		[SerializeField]
		private UILabel _subtext;

		[SerializeField]
		private CloudSaveConflictBlock _conflictPrefab;

		[SerializeField]
		private Layout _conflictLayout;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void SetupBasic()
		{
		}

		private void SetupConflict()
		{
		}

		[UsedImplicitly]
		public void MoreInformationClicked()
		{
		}
	}
}
