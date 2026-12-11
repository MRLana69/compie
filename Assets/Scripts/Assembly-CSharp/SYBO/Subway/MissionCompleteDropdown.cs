using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class MissionCompleteDropdown : Dropdown
	{
		[SerializeField]
		private TextMeshProLocalized _missionDescription;

		[SerializeField]
		private Color _missionTargetColor;

		private MissionEntry _mission;

		public void Initialize(MissionEntry mission)
		{
		}

		private string LocalizeMissionInternal()
		{
			return null;
		}
	}
}
