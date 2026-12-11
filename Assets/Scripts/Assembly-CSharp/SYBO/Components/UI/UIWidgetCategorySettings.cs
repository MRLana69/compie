using System;

namespace SYBO.Components.UI
{
	[Serializable]
	public class UIWidgetCategorySettings
	{
		public string Name;

		public int Order;

		public PrefabInstantiationMode InstantiationMode;
	}
}
