using System;
using JetBrains.Annotations;
using SYBO.Subway.Info;
using UI.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreEventFillerContainerSmall : MonoBehaviour
	{
		[SerializeField]
		private UISprite _fill;

		[SerializeField]
		private UILabel _titleText;

		[SerializeField]
		private UILabel _subtitleText;

		[SerializeField]
		private UITexture _renderTexture;

		[SerializeField]
		private AnimationClip _tokenAnimation;

		[SerializeField]
		private UISprite _icon;

		[SerializeField]
		private AnimationClip _mysteryBoxAnimation;

		[SerializeField]
		private UISprite _subIconEventIcon;

		[SerializeField]
		private RenderTextureObject _starObject;

		[SerializeField]
		private UIButtonOverlayOff _buyButton;

		[SerializeField]
		private Layout _buyButtonLayout;

		[SerializeField]
		private UILabel _buyButtonLabel;

		[SerializeField]
		private UISprite _buyButtonPriceIcon;

		[SerializeField]
		private UISprite _buyButtonPurchasedIcon;

		[SerializeField]
		private AlignTimer _alignTimer;

		[SerializeField]
		private RenderTextureObject _jakeTokenPrefab;

		[SerializeField]
		private RenderTextureObject _trickyTokenPrefab;

		[SerializeField]
		private RenderTextureObject _freshTokenPrefab;

		[SerializeField]
		private RenderTextureObject _spikeTokenPrefab;

		[SerializeField]
		private RenderTextureObject _yutaniTokenPrefab;

		private DefaultRenderTextureSetup _tokenModelRenderTexture;

		private TimeSpan _timeLeft;

		private UnscaledAnimation _mystBoxAnimator;

		private bool _initiated;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void Setup()
		{
		}

		private void OnEnable()
		{
		}

		private void UpdateContent()
		{
		}

		private void UpdateBuyButton()
		{
		}

		private void ResetCurrentFillerDeal()
		{
		}

		private RenderTextureObject GetCharacterTokenModelPrefab(Characters.CharacterId charID)
		{
			return null;
		}

		[UsedImplicitly]
		public void OnClick()
		{
		}
	}
}
