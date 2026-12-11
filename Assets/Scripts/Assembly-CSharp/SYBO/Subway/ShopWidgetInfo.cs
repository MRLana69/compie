using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ShopWidgetInfo
	{
		public Transform Parent;

		public ShopWidget WidgetPrefab;

		public ShopWidgetData Data;

		public InGameNotificationInstance InGameNotificationInstance;

		public ViewportCatcher ViewportCatcher;
	}
}
