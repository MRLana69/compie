using UnityEngine;

public class InRunAverageFPSCounter : MonoBehaviour
{
	private float _runStartedTime;

	private float _runEndedTime;

	private float _runPausedTime;

	private float _runResumedTime;

	private float _appMinimizedTime;

	private float _appResumedTime;

	private float _amountOfTimePaused;

	private int _frameCount;

	private bool _isInitialized;

	private bool _isInRun;

	private bool _isPaused;

	private bool _isSubscribedToOnPause;

	private const int MAX_NUMBER_OF_INTERVALS = 10;

	private string _gpuName;

	public static int runAverageFPS { get; private set; }

	public static int runLength { get; private set; }

	public void Initialize()
	{
	}

	private void SubscribeToGameInstanceEvents()
	{
	}

	private void Update()
	{
	}

	private void RunStarted()
	{
	}

	private void RunEnded()
	{
	}

	private string RoundUpToTargetValue(int total, int factor)
	{
		return null;
	}

	private void PauseChange(bool pause)
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}
}
