using System;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public class DuoPromotion : PromotionDefinition
	{
		[SerializeField]
		private string _titleId;

		[SerializeField]
		private string _subtitleId;

		[SerializeField]
		private string _bannerTextId;

		[SerializeField]
		private SerializableDate _serializedStartDate;

		[SerializeField]
		private SerializableDate _serializedExpireDate;

		[SerializeField]
		private Color _backgroundColorTop;

		[SerializeField]
		private Color _backgroundColoBottom;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _beamColor;

		[SerializeField]
		private string _inAppDataKey;

		[SerializeField]
		private DuoPromotionEntry _entry1;

		[SerializeField]
		private DuoPromotionEntry _entry2;

		private DateTime _startDate;

		private DateTime _expireDate;

		public override string PopupId => null;

		public override string TitleId => null;

		public override string SubtitleId => null;

		public string BanneTextid => null;

		public string InAppDataKey => null;

		public Color BackgroundColorTop => default;

		public Color BackgroundColorBottom => default;

		public Color BeamColor => default;

		public Color FlashColor => default;

		public DuoPromotionEntry Entry1 => null;

		public DuoPromotionEntry Entry2 => null;

		public override DateTime StartTime => default;

		public override DateTime ExpireTime => default;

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
