using System;
using System.Collections;
using System.Collections.Generic;
using UI.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreContainerSmall : MonoBehaviour
	{
		public class StoreContainerSmallPayload
		{
			public Color frameTopColor;

			public Color frameBottomColor;

			public Color fillTopColor;

			public Color fillBottomColor;

			public Color valueColor;

			public Color valueEffectColor;

			public Color lineThroughColor;

			public Color lineThroughShadowColor;

			public Color oldValueColor;

			public Color oldValueEffectColor;

			public Color bannerTopColor;

			public Color bannerBottomColor;

			public string iconName;

			public string valueText;

			public string priceText;

			public string oldValueText;

			public string priceTypeIconName;

			public bool showMostPopular;

			public bool showSale;

			public bool clickable;

			public bool showAdIcon;

			public bool showEventSubIcon;

			public bool showcheckedSubIcon;

			public bool showTimerIcon;

			public bool showStars;

			public Vector3[] starGlintPositions;

			public Action onButtonClicked;

			public Action onInfoButtonClicked;

			public Action<StoreContainerSmall> onContainerShouldRefresh;
		}

		[SerializeField]
		private UISprite _frame;

		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private FitSpriteToWidget _iconFitter;

		[SerializeField]
		private UISprite _subIconCheckMark;

		[SerializeField]
		private UISprite _subIconEventIcon;

		[SerializeField]
		private UILabel _valueLabel;

		[SerializeField]
		private Layout _buttonLayout;

		[SerializeField]
		private AlignTimer _alignTimer;

		[SerializeField]
		private GameObject _clockIcon;

		[SerializeField]
		private UILabel _priceLabel;

		[SerializeField]
		private UISprite _priceIcon;

		[SerializeField]
		private GameObject _adIcon;

		[SerializeField]
		private FitSpriteToWidget _priceIconFitter;

		[SerializeField]
		private UIButtonOverlayOff _buttonStateColor;

		[SerializeField]
		private UILabel _mostPopularLabel;

		[SerializeField]
		private UISprite _mostPopularBackground;

		[SerializeField]
		private GameObject _mostPopularSection;

		[SerializeField]
		private Layout _mostPopularLayout;

		[SerializeField]
		private GameObject _starGlintPrefab;

		[SerializeField]
		private float _starAnimationPause;

		[SerializeField]
		private Layout _valueLayout;

		[SerializeField]
		private GameObject _oldValueSection;

		[SerializeField]
		private UILabel _oldValueLabel;

		[SerializeField]
		private UISprite _lineThrough;

		[SerializeField]
		private UISprite _lineThroughShadow;

		[SerializeField]
		private GameObject _infoIcon;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UITexture _starTexture;

		private DefaultRenderTextureSetup _backgroundStars;

		private StoreContainerSmallPayload _payload;

		private List<GameObject> _starGlints;

		private IEnumerator _starAnimation;

		public StoreContainerSmallPayload payload => null;

		public void Setup(StoreContainerSmallPayload payload)
		{
		}

		private void UpdateButtonColor()
		{
		}

		private IEnumerator ActivateStars()
		{
			return null;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void SetButtonTimeLeft(TimeSpan time)
		{
		}

		private void Update()
		{
		}

		private void SetupBasic()
		{
		}

		public void OnButtonClicked()
		{
		}

		public void OnInfoButtonClicked()
		{
		}
	}
}
