using System;

namespace SYBO.Subway
{
	[Serializable]
	public class CustomHoverboardPowerConfigMapping
	{
		public HoverboardPowerType PowerType;

		public string PauseGroupName;

		public string PausedByGroupName;
	}
}
