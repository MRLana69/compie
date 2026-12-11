using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class FacebookLoginPromotion : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subtitle;

		[SerializeField]
		private UISprite _backgroundSprite;

		[SerializeField]
		private GameObject _loginButton;

		[SerializeField]
		private DinoLogoCharacterHelper _dinoLogoPrefab;

		[SerializeField]
		private float _starAnimationPause;

		[SerializeField]
		private float _starCountDown;

		[SerializeField]
		private List<GameObject> _starPosition;

		[SerializeField]
		private GameObject _starPrefab;

		[SerializeField]
		private GameObject _reconnectContent;

		[SerializeField]
		private UIWidget _modelContainer;

		[SerializeField]
		private int _subPanelOffset;

		private List<GameObject> _stars;

		private DinoLogoCharacterHelper _dino;

		private bool _runAnimations;

		private Action _clickedAction;

		public void Init(string screen, Action clickedAction = null)
		{
		}

		private void SetColors()
		{
		}

		private IEnumerator ActivateStars()
		{
			return null;
		}

		private void OnDisable()
		{
		}

		private void CreateDinoLogo()
		{
		}

		private void ActivateLoginButton(string screen, Action clickedAction = null)
		{
		}

		private void ActivateReconnectBar()
		{
		}
	}
}
