using System;
using Info;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public class BoardPromotion : PromotionDefinition
	{
		[SerializeField]
		private Boards.BoardId _boardId;

		[SerializeField]
		private Color _backgroundColor;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _beamColor;

		public Boards.BoardId BoardId => Boards.BoardId.normal;

		public Color BackgroundColor => default;

		public Color BeamColor => default;

		public Color FlashColor => default;

		public override DateTime StartTime => default;

		public override DateTime ExpireTime => default;

		public override string TitleId => null;

		public override string SubtitleId => null;

		public override string PopupId => null;

		protected override bool IsActiveCheck => false;

		public override string GetPurchaseFailureFlurryEventValue()
		{
			return null;
		}

		public override string GetPurchaseSuccessFlurryEventValue()
		{
			return null;
		}

		public override bool ShouldTrackPopupCloseFlurryEvent()
		{
			return false;
		}
	}
}
