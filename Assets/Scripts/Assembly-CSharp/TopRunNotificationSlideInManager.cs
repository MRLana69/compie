using System;
using JetBrains.Annotations;
using UnityEngine;

public class TopRunNotificationSlideInManager : MonoBehaviour
{
	private int[] _warningTimesInMinutes;

	private bool[] _areWarningTimesGameOnly;

	private bool _isCurrentWarningTimerGameOnly;

	private const string GAME_OBJECT_NAME = "TopRunNotificationManager";

	private static TopRunNotificationSlideInManager _instance;

	private float timeUntilSlideInInSeconds;

	private int timeToShowOnLabel;

	private float timeLeftForCurrentWarning;

	private bool _doUseTimer;

	private DateTime _originalTourEndDate;

	private static bool _applicationIsQuitting;

	public static TopRunNotificationSlideInManager instance => null;

	public static void Init()
	{
	}

	private void Update()
	{
	}

	private void InitiateWarningTimes()
	{
	}

	private void CalculateNextWarningTime()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void TournamentChanged(object sender, EventArgs eventArg)
	{
	}

	[UsedImplicitly]
	private void OnApplicationQuit()
	{
	}
}
