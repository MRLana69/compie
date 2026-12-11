using System;
using System.Globalization;
using Info;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public class BoardBundlePromotion : PromotionDefinition
	{
		private const string ONLINE_SETTINGS_KEY_ENABLE_BOARD_BUNDLE_SALE = "active_board_bundle_sale";

		private const string BOARD_BUNDLE_SALE_DISABLED_VALUE = "off";

		private static readonly CultureInfo ONLINESETTINGS_DATETIME_CULTUREINFO;

		[SerializeField]
		private Boards.BoardId _boardId;

		[SerializeField]
		private Hoverboard.BoardAbility _boardAbility;

		[SerializeField]
		private string _bundleTier01;

		[SerializeField]
		private string _bundleTier02;

		[SerializeField]
		private Color _backgroundColorTop;

		[SerializeField]
		private Color _backgroundColorBottom;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _beamColor;

		[SerializeField]
		private PromotionPresentation _boardBundlePresentation;

		[SerializeField]
		private PromotionPresentation _boardBundleTier01Presentation;

		[SerializeField]
		private PromotionPresentation _boardBundleTier02Presentation;

		[SerializeField]
		private Vector3 _modelPosition;

		[SerializeField]
		private Vector3 _modelRotation;

		[SerializeField]
		private Color _bestSplatBgColor;

		[SerializeField]
		private Color _bestSplatLabelColor;

		public Boards.BoardId BoardId => Boards.BoardId.normal;

		public string BundleTier01 => null;

		public string BundleTier02 => null;

		public PromotionPresentation BoardBundlePresentation => null;

		public PromotionPresentation BoardBundleTier01Presentation => null;

		public PromotionPresentation BoardBundleTier02Presentation => null;

		public Color BestSplatBgColor => default;

		public Color BestSplatLabelColor => default;

		public override DateTime StartTime => default;

		public Hoverboard.BoardAbility BoardAbility => Hoverboard.BoardAbility.None;

		public Vector3 ModelPosition => default;

		public Vector3 ModelRotation => default;

		public Color BackgroundColorTop => default;

		public Color BackgroundColorBottom => default;

		public Color FlashColor => default;

		public Color BeamColor => default;

		public override DateTime ExpireTime => default;

		protected override bool IsActiveCheck => false;

		public override string TitleId => null;

		public override string SubtitleId => null;

		public override string PopupId => null;

		private DateTime BoardStartAvailabilityDate(Boards.BoardId boardId)
		{
			return default;
		}

		public DateTime BoardExpirationDate(Boards.BoardId boardId)
		{
			return default;
		}

		private DateTime DefaultExpirationDateForHoverboard(Boards.BoardId bId)
		{
			return default;
		}

		private bool IsOnlineSettingsDisabled()
		{
			return false;
		}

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
