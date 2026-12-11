using System;
using System.Collections;
using System.Collections.Generic;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

public class WeekendSaleBanner : MonoBehaviour
{
	public enum WeekendSaleType
	{
		COINS = 0,
		KEYS = 1
	}

	[SerializeField]
	private UISprite _fill;

	[SerializeField]
	private UILabel _titleText;

	[SerializeField]
	private UILabel _subtitleText;

	[SerializeField]
	private GameObject _coinSprites;

	[SerializeField]
	private GameObject _keySprites;

	[SerializeField]
	private float _starAnimationPause;

	[SerializeField]
	private float _starCountDown;

	[SerializeField]
	private List<GameObject> _starPosition;

	[SerializeField]
	private GameObject _starPrefab;

	[SerializeField]
	private UILabel _timerLabel;

	[SerializeField]
	private AlignTimer _alignTimer;

	private List<GameObject> _stars;

	private IEnumerator _starAnimation;

	private DateTime _endDateTime;

	public void Init(DateTime endTime, WeekendSaleType type)
	{
	}

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private IEnumerator ActivateStars()
	{
		return null;
	}
}
