namespace SYBO.TouchConsolePro;

public class TouchConsoleSettings
{
	public enum SelectedTouchDetector
	{
		NONE = 0,
		TWO_FINGER_SWIPE_DOWN = 1,
		THREE_FINGERS_HELD = 2,
		SINGLE_FINGER_HELD = 3
	}

	public bool AutoSetGameVersion;

	public bool EnableInEditor;

	public string GameVersion;

	public string OpenAndCloseKeys;

	public bool ShowOnException;

	public SelectedTouchDetector TouchDetector;

	public float MobileScaleFactorPortrait;

	public float MobileScaleFactorLandscape;

	public bool ShowSeparateExceptionButton;

	public bool ShowSeparateAssertButton;
}
