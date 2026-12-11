using System.Collections;
using System.Collections.Generic;
using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway.UI
{
	public class GenericBaseTooltip<TType> : SimpleTooltip<TType> where TType : GenericTooltipData
	{
		[SerializeField]
		private TextMeshProLocalized _localized;

		[SerializeField]
		private List<TooltipArrowAnchorPosition> _arrowAnchorPositions;

		[SerializeField]
		private RectTransform _arrowRoot;

		[SerializeField]
		private float _arrowSize;

		[SerializeField]
		private RectTransform _graphicsRoot;

		[SerializeField]
		private Animation _clickAnimation;

		[SerializeField]
		private RectTransform _bubbleRoot;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Animation _spawnAnimation;

		public override TooltipLocation Location => TooltipLocation.Other;

		protected override void OnInitialize(TType data)
		{
		}

		private IEnumerator NextFrameInitialize()
		{
			return null;
		}

		protected void SetAnchorPoint(TooltipArrowAnchor anchor)
		{
		}

		public override void OnTooltipClicked()
		{
		}

		private Vector2 GetArrowOffset(TooltipArrowAnchor anchor)
		{
			return default;
		}
	}
}
