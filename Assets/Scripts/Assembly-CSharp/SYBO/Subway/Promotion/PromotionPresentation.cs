using System;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	[Serializable]
	public class PromotionPresentation
	{
		[SerializeField]
		private Color _backgroundColorTop;

		[SerializeField]
		private Color _backgroundColorBottom;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _beamColor;

		public Color BackgroundColorTop => default;

		public Color BackgroundColorBottom => default;

		public Color BeamColor => default;

		public Color FlashColor => default;
	}
}
