using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class SectionHeaderWidget : ShopWidget
	{
		[SerializeField]
		protected TextMeshProLocalized _headerText;

		[SerializeField]
		private TextMeshProLocalized _descriptionText;

		[SerializeField]
		private SYBOButton _infoButton;

		[SerializeField]
		private RectTransform _tooltipAnchor;

		[SerializeField]
		private RectTransform _cooltipContainer;

		private string _headlineTextKey;

		private string _descriptionTextKey;

		private string _tooltipTextKey;

		private bool _showInfo;

		protected string LocalizedHeadline => null;

		private string LocalizedDescription => null;

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		protected virtual void UpdateHeader()
		{
		}

		private void HandleInfoClick()
		{
		}

		protected override void OnDestroy()
		{
		}
	}
}
