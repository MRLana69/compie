using SYBO.Common;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class FacebookConnectSlice : Slice
	{
		private const string DescriptionKey = "ui.fb.friendsTagLine";

		private const string DescriptionNoRewardKey = "ui.fb.topRunPrompt";

		[SerializeField]
		private CloudSaveProviderWidget _cloudSaveWidget;

		[SerializeField]
		private ConnectSocialProviderWidget _connectFacebookWidget;

		[SerializeField]
		private TMP_Text _descriptionText;

		[SerializeField]
		private TextMeshProClickLink _clickLink;

		public override void PrepareShow()
		{
		}

		private void HandleOnLinkClicked(string link, int linkIndex)
		{
		}

		public override void Hide()
		{
		}
	}
}
