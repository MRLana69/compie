using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class MissionsDebugItem : BaseDebugItem
	{
		[SerializeField]
		private TextMeshProUGUI _missionSetLabel;

		[SerializeField]
		private SYBOButton _increaseSetButton;

		[SerializeField]
		private SYBOButton _maxMissionSetButton;

		[SerializeField]
		private SYBOButton _maxMissionSetDisabledButton;

		[SerializeField]
		private ActiveMissionDebugItem[] _activeMissions;

		private MissionsManager _manager;

		protected override void Awake()
		{
		}

		private void UpdateDisplay(MissionSetData data = null)
		{
		}

		private void UpdateMissionSet()
		{
		}

		private void HandleMaxMissionSet()
		{
		}

		private void HandleIncreaseMissionSet()
		{
		}

		private void UpdateActiveMissions()
		{
		}

		private void OnDestroy()
		{
		}
	}
}
