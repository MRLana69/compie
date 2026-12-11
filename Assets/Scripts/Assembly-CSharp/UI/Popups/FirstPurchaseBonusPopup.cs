using UnityEngine;

namespace UI.Popups
{
	public class FirstPurchaseBonusPopup : UIPopup
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subTitle;

		[SerializeField]
		private UILabel _getNowButtonLabel;

		private UIModelController _uiModelController;

		protected override float screenOffset => 0f;

		private void Awake()
		{
		}

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void SetupTexts()
		{
		}

		public void OnGetNowButtonClick()
		{
		}

		public void OnClosePopup()
		{
		}
	}
}
