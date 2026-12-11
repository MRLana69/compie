using System;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	public abstract class PromotionDefinition : ScriptableObject
	{
		[SerializeField]
		private bool _isEnabled;

		[SerializeField]
		private string _promotionId;

		[SerializeField]
		private Texture2D _stickerTexture;

		[SerializeField]
		private Color _titleTextColor;

		[SerializeField]
		private Color _subtitleTextColor;

		[SerializeField]
		private Color _timerBgColor;

		[SerializeField]
		private Color _timerTextColor;

		[SerializeField]
		private Vector2 _stickerPosition;

		[SerializeField]
		private Vector2 _stickerSize;

		[SerializeField]
		private ShopEventContainerCellAppearancePayload _cellAppearancePayload;

		[SerializeField]
		private AnimationClip _cellModelAnimationClip;

		[SerializeField]
		private Vector3 _cellModelPosition;

		[SerializeField]
		private Vector3 _cellModelRotation;

		[SerializeField]
		private Vector3 _cellModelScale;

		public bool useWideCellSettings;

		public Vector3 cellModelSecondaryPosition;

		public Vector3 cellModelSecondaryRotation;

		public Vector3 cellModelSecondaryScale;

		[SerializeField]
		private GameObject _buttonPrefab;

		public bool IsActive => false;

		protected virtual bool IsActiveCheck => false;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public abstract string PopupId { get; }

		public abstract string TitleId { get; }

		public abstract string SubtitleId { get; }

		public abstract DateTime StartTime { get; }

		public abstract DateTime ExpireTime { get; }

		public string PromotionId => null;

		public Texture2D StickerTexture => null;

		public Color TitleTextColor => default;

		public Color SubtitleTextColor => default;

		public Color TimerBgColor => default;

		public Color TimerTextColor => default;

		public ShopEventContainerCellAppearancePayload CellAppearancePayload => null;

		public AnimationClip CellModelAnimationClip => null;

		public Vector3 CellModelPosition => default;

		public Vector3 CellModelRotation => default;

		public Vector3 CellModelScale => default;

		public GameObject ButtonPrefab => null;

		public long StartTimeUnix => 0L;

		public long ExpireTimeUnix => 0L;

		public TimeSpan TimeLeft => default;

		public Vector2 StickerPosition => default;

		public Vector2 StickerSize => default;

		public abstract string GetPurchaseSuccessFlurryEventValue();

		public abstract string GetPurchaseFailureFlurryEventValue();

		public abstract bool ShouldTrackPopupCloseFlurryEvent();
	}
}
