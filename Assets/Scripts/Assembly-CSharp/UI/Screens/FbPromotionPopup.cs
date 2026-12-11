using System.Collections;
using System.Collections.Generic;
using UI.Generic.Layout;
using UI.Popups;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Screens
{
	public class FbPromotionPopup : UIPopup
	{
		[SerializeField]
		private UILabel _headlineLabel;

		[SerializeField]
		private UILabel _sublineLabel;

		[SerializeField]
		private UISprite _0BackgroundSprite;

		[SerializeField]
		private UISprite _1BackgroundSprite;

		[SerializeField]
		private UISprite _coinSignSprite;

		[SerializeField]
		private UISprite _coinSignTriangleSprite;

		[SerializeField]
		private UISprite _coinSignBGSprite;

		[SerializeField]
		private UISprite _coinSignTriangleBGSprite;

		[SerializeField]
		private UILabel _coinSignAmountLabel;

		[SerializeField]
		private UILabel _coinSignTextLabel;

		[SerializeField]
		private Layout _coinSignLayout;

		[SerializeField]
		private UISprite _dinoSignSprite;

		[SerializeField]
		private UISprite _dinoSignTriangleSprite;

		[SerializeField]
		private UISprite _dinoSignBGSprite;

		[SerializeField]
		private UISprite _dinoSignTriangleBGSprite;

		[SerializeField]
		private UILabel _dinoSignTextLabel;

		[SerializeField]
		private UISprite _coinGlowSprite;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private GameObject _facebookLogoSprite;

		[SerializeField]
		private List<GameObject> _starPosition;

		[SerializeField]
		private GameObject _starPrefab;

		[SerializeField]
		private float _starCountDown;

		[SerializeField]
		private Animation _buttonBounce;

		[SerializeField]
		private Animation _buttonSlideStar;

		[SerializeField]
		private FacebookDinoLogoRenderTextureSetup _dinoCharacterRenderTextureSetup;

		private List<GameObject> _stars;

		private bool _runAnimations;

		protected override float screenOffset => 0f;

		protected override void Show()
		{
		}

		protected override void Hide()
		{
		}

		private void OnEnable()
		{
		}

		private void Localization()
		{
		}

		private void SetColors()
		{
		}

		private void OnDisable()
		{
		}

		private void ActivateAnimations()
		{
		}

		private IEnumerator RunAnimations()
		{
			return null;
		}

		private void ActivateDinoLogoAnimation()
		{
		}

		public void OnConnectClicked()
		{
		}

		private void OnFacebookLoginResult(bool loggedIn)
		{
		}
	}
}
