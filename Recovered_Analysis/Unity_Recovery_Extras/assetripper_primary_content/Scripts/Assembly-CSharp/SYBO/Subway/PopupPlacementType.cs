using SYBO.Subway.Meta.Data;

namespace SYBO.Subway;

public struct PopupPlacementType(PopupType type, bool runtimeGroup, PopupPlacement placement)
{
	public PopupType Type = PopupType.None;

	public bool RuntimeGroup = false;

	public PopupPlacement Placement = PopupPlacement.None;
}
