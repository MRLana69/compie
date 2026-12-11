using System;
using SYBO.Common;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;

namespace SYBO.Subway
{
	public class EliteChallengeHeaderWidget : MonoBehaviour
	{
		private const string ConnectionErrorKey = "ui.dropdown.connectionError";

		private const string CheckSettingsKey = "ui.dropdown.checkSettings";

		[SerializeField]
		private GameObject _ineligibleGroup;

		[SerializeField]
		private GameObject _eligibleGroup;

		[SerializeField]
		private GameObject _joinedGroup;

		[SerializeField]
		private GameObject _eligibleHasNetwork;

		[SerializeField]
		private GameObject _eligibleNoNetwork;

		[SerializeField]
		private GameObject _joinedHasNetwork;

		[SerializeField]
		private GameObject _joinedNoNetwork;

		[SerializeField]
		private EventChannelUserWarning _userWarningEvent;

		[SerializeField]
		private SYBOButton _enterButton;

		[SerializeField]
		private TextMeshProLocalized _ineligibleText;

		private Action _enterCallback;

		private ChallengeInstanceData _challenge;

		public void Initialize(ChallengeInstanceData challenge, Action onEntered)
		{
		}

		private void OnNetworkChanged(bool hasNetwork)
		{
		}

		private string GetIneligibleText()
		{
			return null;
		}

		private void Awake()
		{
		}

		private void OnEnteredClicked()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
