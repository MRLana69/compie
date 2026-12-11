using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class MailboxPopupSlice : Slice
	{
		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _bodyText;

		[SerializeField]
		private TMP_Text _openLinkText;

		[SerializeField]
		private TMP_Text _acceptText;

		[SerializeField]
		private GameObject _attachmentGroup;

		[SerializeField]
		private ModularRewardWidget _attachment;

		[SerializeField]
		private Transform _3dModelRoot;

		[SerializeField]
		private Camera _3dModelCamera;

		[SerializeField]
		private TextureLoader _dynamicImage;

		[SerializeField]
		private LayoutElement _dynamicImageContainer;

		[SerializeField]
		private GameObject _acceptButton;

		[SerializeField]
		private GameObject _claimButton;

		[SerializeField]
		private GameObject _openLinkButton;

		private Mail _currentMail;

		private List<GameObject> _createdAttachments;

		private List<RewardItemData> _pendingRewards;

		private RewardViewSystem _rewardViewSystem;

		public static MailboxNavigationStateInfo GetStateInfo(Mail mail)
		{
			return null;
		}

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void DisplayMail(Mail mail)
		{
		}

		private void PrepareAttachments(List<RewardItemData> rewards)
		{
		}

		public void HandleAcceptClick()
		{
		}

		public void HandleOpenLink()
		{
		}

		private void OnLeaveAfterLink(UIDialogWindowResult result)
		{
		}

		public void HandleClaimClick()
		{
		}

		private void OnLastRewardShown()
		{
		}

		public void HandleCloseClick()
		{
		}

		private void MarkAsReadAndClose()
		{
		}

		private void ClosePopup()
		{
		}
	}
}
