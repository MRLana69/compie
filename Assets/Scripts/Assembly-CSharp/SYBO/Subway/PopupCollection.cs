using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class PopupCollection
	{
		private int _maxPopupsToShow;

		private List<PopupPlacementType> _eligiblePopups;

		public PopupCollection(int maxPopupsToShow)
		{
		}

		public PopupCollection()
		{
		}

		public void SetMaxPopupsToShow(int value)
		{
		}

		public bool TryOpenFirstOfPlacement(PopupPlacement placement)
		{
			return false;
		}

		public void Add(List<PopupEntry> popups, PopupPlacement placement)
		{
		}
	}
}
