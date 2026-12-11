using System;
using System.Collections;
using System.Collections.Generic;
using Info;
using SYBO.Subway.Promotion;
using UI.Generic.Layout;
using UnityEngine;

namespace UI.Popups.BoardBundlePopupInternal
{
	[Serializable]
	public class BoardBundleItem
	{
		private const float DEFAULT_SCALE_FACTOR = 11f;

		private const float TRAIL_PARTICLE_SYSTEM_START_ROTATION = 150f;

		private const float TRAIL_PARTICLE_SYSTEM_END_ROTATION = 210f;

		private const float TRAIL_PARTICLE_SYSTEM_RATE_OVER_TIME = 3f;

		private static readonly Vector3 MODEL_POSITION;

		private static readonly Vector3 MODEL_LOCAL_ROTATION;

		private static readonly Vector3 FX_POSITION;

		private static readonly Vector3 TRAIL_SCALE;

		private static readonly Quaternion TRAIL_ROTATION;

		private static readonly Vector3 TRAIL_PARTICLE_SYSTEM_POSITION;

		[SerializeField]
		private Transform _boardAnchor;

		[SerializeField]
		private Transform _boardBottomAnchor;

		[SerializeField]
		private HorizontalLayout _boardLayouter;

		[SerializeField]
		private BundleIcon _boardIcon;

		[SerializeField]
		private UILabel _boardPriceLabel;

		[SerializeField]
		private List<BundleIcon> _bundleIcons;

		[SerializeField]
		private UISprite _background;

		[SerializeField]
		private List<UISprite> _bgFlares;

		[SerializeField]
		private UISprite _bgFlash;

		[SerializeField]
		private UISprite _bestSplat;

		[SerializeField]
		private GameObject _starsDecoration;

		private Boards.BoardId _boardId;

		private ATeleboardMenuEffect _teleboardMenuEffect;

		private GameObject _boardRoot;

		public void Init(Boards.BoardId boardId, string price)
		{
		}

		public void GainFocus()
		{
		}

		public void Show()
		{
		}

		public void LoseFocus()
		{
		}

		public void SetupBoard(List<int> themes)
		{
		}

		private void SetupBoard(Transform modelPosition, Boards.BoardId boardId, List<int> themes)
		{
		}

		public void SetUpPresentation(PromotionPresentation presentation)
		{
		}

		public void SetUpSplat(Color splatBgColor, Color splatLabelColor)
		{
		}

		public void ShowStars(bool show)
		{
		}

		private IEnumerator TeleboardEffect()
		{
			return null;
		}

		private void SetupTrail(GameObject trail, Vector3 trailPosition)
		{
		}

		private void SetupTrailParticleSystem(ParticleSystem trailParticleSystem)
		{
		}

		public void SetupThemeInfo(int theme, int powerIndex)
		{
		}

		private void SetupThemeInfo(Boards.BoardId boardId, int theme, int powerIndex)
		{
		}

		public void Align()
		{
		}
	}
}
