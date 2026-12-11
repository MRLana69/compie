using SYBO.Components.UI;

namespace SYBO.Subway
{
	public class InfoPopupStateInfo : StateInfo
	{
		public InfoPopupData PopupData;

		public static InfoPopupStateInfo Build(string title, string imageId, params InfoPopupItemData[] items)
		{
			return null;
		}

		public static InfoPopupStateInfo Build(string title, string imageId, params string[] items)
		{
			return null;
		}
	}
}
