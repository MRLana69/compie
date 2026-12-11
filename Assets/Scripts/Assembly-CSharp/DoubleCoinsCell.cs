using System.Collections;
using System.Collections.Generic;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.Generic.Layout;
using UnityEngine;

public class DoubleCoinsCell : MonoBehaviour
{
	[SerializeField]
	private UILabel _titleLabel;

	[SerializeField]
	private UILabel _subTitleLabel;

	[SerializeField]
	private UIButtonOverlayOff _priceButton;

	[SerializeField]
	private Layout _priceButtonLayout;

	[SerializeField]
	private UILabel _priceButtonLabel;

	[SerializeField]
	private UISprite _priceButtonBoughtCheckmark;

	[SerializeField]
	private float _starAnimationPause;

	[SerializeField]
	private float _starCountDown;

	[SerializeField]
	private List<GameObject> _starPosition;

	[SerializeField]
	private GameObject _starPrefab;

	private List<GameObject> _stars;

	private IEnumerator _starAnimation;

	private string _doubleCoinsInAppId;

	public void Init()
	{
	}

	private void Setup()
	{
	}

	private void SetColors()
	{
	}

	private void UpdatePriceButton()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void SetCallbacks()
	{
	}

	private void RemoveCallbacks()
	{
	}

	private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
	{
	}

	private IEnumerator ActivateStars()
	{
		return null;
	}

	public void OnPurchaseClicked()
	{
	}
}
