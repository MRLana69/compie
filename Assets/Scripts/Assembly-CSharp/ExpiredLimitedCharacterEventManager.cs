public class ExpiredLimitedCharacterEventManager : IEventManager
{
	private SSEventType _eventType;

	private long _eventID;

	public static ExpiredLimitedCharacterEventManager Create(SSEventType eventType, long eventID)
	{
		return null;
	}

	private void Initialize(SSEventType eventType, long eventID)
	{
	}

	public SSEventType GetEventType()
	{
		return SSEventType.None;
	}

	public long GetEventID()
	{
		return 0L;
	}

	public bool IsEventActive()
	{
		return false;
	}

	private bool ShouldEventBeAvailable()
	{
		return false;
	}

	public T GetEventValue<T>(out bool found)
	{
		found = default;
		return default;
	}

	public void GetPopupTitle(out string firstLine, out string secondLine)
	{
		firstLine = null;
		secondLine = null;
	}

	public void GetPopupDescription(out string firstTitle, out string secondTitle)
	{
		firstTitle = null;
		secondTitle = null;
	}

	public void GetRibbonDescription(out string firstLine, out string secondLine, out string thirdLine)
	{
		firstLine = null;
		secondLine = null;
		thirdLine = null;
	}

	public void SaveProgress()
	{
	}
}
