using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ShopLayoutData
	{
		public string Layout;

		public string Identifier;

		[Required]
		public ShopWidgetData[] Widgets;
	}
}
