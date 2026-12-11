using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	[EasyScriptableObject]
	public class ViewConfigLibrary : ScriptableObjectSystem
	{
		[SerializeField]
		private ViewConfigMapping[] _viewConfigs;

		[SerializeField]
		private SliceViewConfigMapping[] _sliceViewMapping;

		[SerializeField]
		private ProductViewConfigMapping[] _inspectViewMapping;

		[SerializeField]
		private PromotionPopupTypeMapping[] _promotionTypeMapping;

		private Dictionary<string, ViewConfig> _viewConfigsDict;

		public ViewConfigMapping[] GetViewConfigMapping()
		{
			return null;
		}

		public void ShowDialog(UIDialogWindowStateInfo info)
		{
		}

		public ViewConfig GetView(string id)
		{
			return null;
		}

		public ViewConfigId GetViewId(ViewConfig viewConfig)
		{
			return default;
		}

		private void PopulateDictionary()
		{
		}

		public ViewConfigId GetViewConfigByRewardType(RewardType type)
		{
			return default;
		}

		public ViewConfigId GetInspectViewForProductType(ProductType type)
		{
			return default;
		}

		public ViewConfigId GetViewPromotionType(PromotionPopupType type)
		{
			return default;
		}
	}
}
