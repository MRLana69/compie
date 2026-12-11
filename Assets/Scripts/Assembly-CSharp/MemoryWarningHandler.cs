using System;
using AppRefresh;
using UnityEngine;

public class MemoryWarningHandler : MonoBehaviour
{
	private bool _warningOccuredInSession;

	private bool _hasLoggedOneMemoryWarningInSession;

	private int _numberOfRunsSinceStartup;

	private static readonly int[] BUCKETS_TIME_SINCE_STARTUP;

	private static readonly int[] BUCKETS_UI_AMOUNT;

	private static readonly int[] BUCKETS_RUNS;

	private const string MEMORY_CLEANUP_ENABLED_KEY = "memory_cleanup_enabled";

	private const bool MEMORY_CLEANUP_ENABLED_DEFAULT_VALUE = true;

	private bool _memoryCleanUpEnabled;

	private DateTime _lastMemoryCleanUpTime;

	private const string MEMORY_CLEANUP_COOLDOWN_KEY = "memory_cleanup_cooldown";

	private const int MEMORY_CLEANUP_COOLDOWN_DEFAULT_VALUE = 10;

	private TimeSpan _memoryCleanUpCooldown;

	private bool _frontScreenHasShownOnce;

	private string _activeScreenDuringCleanup;

	public static MemoryWarningHandler instance;

	public string activeScreenDuringCleanup => null;

	private void Start()
	{
	}

	private void Destroy()
	{
	}

	private void OnLowMemoryWarningReceived()
	{
	}

	private void LogEndOfSessionMemoryWarningStatus()
	{
	}

	private void OnApplicationPause(bool isPaused)
	{
	}

	private void IncrementRuns()
	{
	}

	private void UpdateOnlineSettingsValues()
	{
	}

	private void OnChangedScreen(string screenName)
	{
	}

	private void OnAppRefresh(RefreshType refreshType)
	{
	}

	private bool HasMemoryCleanupCooldownExpired()
	{
		return false;
	}

	private bool IsMemoryCleanupCurrentlyAllowed()
	{
		return false;
	}

	public static void StartTracking()
	{
	}

	private static void Log(string msg)
	{
	}
}
