using System;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class EndRunPromotionBannerMapping
	{
		public PromotionEndRunBannerWidgetType type;

		public GameObject widgetPrefab;

		public string ID => null;
	}
}
