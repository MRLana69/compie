using System.Collections;
using System.Collections.Generic;
using System.Text;

public class FPSLog
{
	private static FPSLog _instance;

	private bool _logging;

	private int _frameCount;

	private int _fps;

	private double _timeElapsed;

	private double _totalTimeElapsed;

	private double _timeSinceLog;

	private double _timeToLog;

	private StringBuilder _fpsLog;

	private const int MAX_LOG_SIZE = 1000;

	private bool _loggingFrameTimes;

	private List<float> _frameTimes;

	private StringBuilder _frameTimeLog;

	private bool previousColliderState;

	private int originalScreenTimeout;

	private IEnumerator _updateCoroutine;

	private const string GOOGLE_SCRIPT_URL = "https://script.google.com/macros/s/AKfycbz2lBaGXHu05CgN1mXAr217sresz20BwK_3YwuHO2sHx_eJu5g/exec";

	private const string GOOGLE_SHEET_ID = "1d4AZJWVKm1c438UX21RZIMHGpzjRd013Bmk10_n5tmU";

	private string _groupingUsed;

	private const string GROUPING_DEFAULT_NAME = "FPS_Data";

	private const string GROUPING_UNCAPPED_NAME = "FPS_Data_Uncapped";

	private const string GROUPING_FRAMETIME_DEFAULT_NAME = "FrameTime_Data";

	private const string GROUPING_FRAMETIME_UNCAPPED_NAME = "FrameTime_Data_Uncapped";

	private const string UPLOAD_SUCCESS_RESPONSE = "Upload Successful";

	private const string CONNECTION_TEST_SUCCESS_RESPONSE = "Connection Established";

	private const string SPREADSHEET_ID_PARAMETER_KEY = "ssid";

	private const string WORKSHEET_NAME_PARAMETER_KEY = "sheet";

	private const string ACTION_PARAMETER_KEY = "action";

	private const string GROUPBY_PARAMETER_KEY = "groupby";

	private const string ACTION_CONNECT_TEST_PARAMETER_VALUE = "ConnectionTest";

	private const string ACTION_UPLOAD_PARAMETER_VALUE = "POST";

	private const string DATA_DEFAULT_PARAMETER_KEY = "val";

	private const string DATA_TARGETFRAMERATE_PARAMETER_KEY = "targetframerate";

	private bool _skipEntry;

	private bool _retryUploadIfFailed;

	public const int DEFAULT_AUTORUN_LENGTH = 600;

	private int _autoRunLength;

	private bool _useCustomFramerate;

	private int _targetFramerate;

	public const int DEFAULT_PERFORMANCE_DEVICE_FRAMERATE = 60;

	public const int LOW_PERFORMANCE_DEVICE_FRAMERATE = 20;

	public const int HIGH_PERFORMANCE_DEVICE_FRAMERATE = 40;

	public const int HIGH_PERFORMANCE_IOS_DEVICE_FRAMERATE = 30;

	public const int DEFAULT_LOGGING_FREQUENCY = 60;

	public bool RunTestologyCappedTest;

	public bool RunTestologyUnCappedTest;

	private string _lastCappedRunResult;

	private string _lastUncappedRunResult;

	public static FPSLog instance => null;

	public int autoRunLength => 0;

	public int targetFramerate => 0;

	public bool useCustomFramerate => false;

	private string SetLastRunResult
	{
		set
		{
		}
	}

	public bool IsLoggingFPS { get; private set; }

	public bool IsUploadingFPS { get; private set; }

	public void SetFPSUpload(bool value)
	{
	}

	public void SetFPSFramerate(int value = 0)
	{
	}

	public void SetFPSAutoLength(int value = 0)
	{
	}

	public void StartAutoFPSTest(bool runPreset = false, bool runFrameTimes = false)
	{
	}

	private IEnumerator FPSTestRoutine(bool runPreset = false, bool runFrameTimes = false)
	{
		return null;
	}

	private void ResetAutoFPS()
	{
	}

	public void SetFPSLogging(bool shouldEnable, int frequency = 60)
	{
	}

	private IEnumerator AutoFPSTest()
	{
		return null;
	}

	private void RunStarted()
	{
	}

	private void RunEnded()
	{
	}

	private IEnumerator SendFPSAndFrameTime2Google(string fps, string frametimes)
	{
		return null;
	}

	private void PauseChanged(bool isPaused)
	{
	}

	private IEnumerator Update()
	{
		return null;
	}

	private void Log()
	{
	}

	public bool TestGoogleConnection()
	{
		return false;
	}

	public KeyValuePair<bool, string> SendRequest(string url, float timeout)
	{
		return default;
	}

	private IEnumerator Send2GoogleSheet(string dataPoints)
	{
		return null;
	}
}
