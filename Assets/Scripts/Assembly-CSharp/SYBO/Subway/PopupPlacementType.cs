using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public struct PopupPlacementType
	{
		public PopupType Type;

		public bool RuntimeGroup;

		public PopupPlacement Placement;

		public PopupPlacementType(PopupType type, bool runtimeGroup, PopupPlacement placement)
		{
			Type = PopupType.None;
			RuntimeGroup = false;
			Placement = PopupPlacement.None;
		}
	}
}
