using System;
using SYBO.Subway.Info;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public class CharacterPromotion : PromotionDefinition
	{
		[SerializeField]
		private string _characterIdStr;

		[SerializeField]
		private AnimationClip[] _characterAnimations;

		[SerializeField]
		private bool _useSpecialAssets;

		[SerializeField]
		private int _themeIndex;

		[SerializeField]
		private Color _backgroundColorTop;

		[SerializeField]
		private Color _backgroundColoBottom;

		[SerializeField]
		private Color _flashColor;

		[SerializeField]
		private Color _beamColor;

		public SYBO.Subway.Info.Characters.CharacterId CharacterId => SYBO.Subway.Info.Characters.CharacterId.slick;

		public AnimationClip[] CharacterAnimations => null;

		public bool UseSpecialAssets => false;

		public int ThemeIndex => 0;

		public Color BackgroundColorTop => default;

		public Color BackgroundColorBottom => default;

		public Color BeamColor => default;

		public Color FlashColor => default;

		public override string TitleId => null;

		public override string SubtitleId => null;

		public override string PopupId => null;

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
