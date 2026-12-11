using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class ActiveMissionDebugItem : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _missionDescription;

		[SerializeField]
		private TextMeshProUGUI _progressLabel;

		[SerializeField]
		private SYBOButton _progressButton;

		[SerializeField]
		private SYBOButton _disabledProgressButton;

		[SerializeField]
		private SYBOButton _completeButton;

		[SerializeField]
		private TextMeshProUGUI _buttonLabel;

		[Space]
		[SerializeField]
		private GameObject _checkmark;

		private int _increment;

		private MissionEntry _data;

		public void Awake()
		{
		}

		public void UpdateDisplay(MissionEntry data)
		{
		}

		private void CompleteMission()
		{
		}

		private void UpdateProgress()
		{
		}

		public void OnDestroy()
		{
		}
	}
}
