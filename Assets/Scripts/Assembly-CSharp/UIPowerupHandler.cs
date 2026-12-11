using System.Collections.Generic;
using Info;
using UnityEngine;

public class UIPowerupHandler : MonoBehaviour
{
	public GameObject PowerupPrefab;

	private int _screenOffset;

	private int _bottomOffset;

	private List<UIPowerupHelper> _powerupSlots;

	private bool _isPowerupButtonsShowing;

	private const int MAX_SHOWABLE_PROGRESS_BARS = 8;

	private int previousSlotAmountLastFrame;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void HandleSlideInPowerUpShow()
	{
	}

	private void HandleSlideInPowerUpHide()
	{
	}

	private void Update()
	{
	}

	private void DisablePowerupSlot(UIPowerupHelper slot)
	{
	}

	private void SetPowerupSlotContent(ActivePowerup powerup, int i)
	{
	}

	private void InstantiatePowerupSlots(int amount)
	{
	}

	private void SetPowerupSlotPosition(int i)
	{
	}

	private void ReanchorPowerupSlots()
	{
	}

	public float getSliderHights(int i, int slotPosition)
	{
		return 0f;
	}

	public int getNumberOfSpaces(int i)
	{
		return 0;
	}
}
