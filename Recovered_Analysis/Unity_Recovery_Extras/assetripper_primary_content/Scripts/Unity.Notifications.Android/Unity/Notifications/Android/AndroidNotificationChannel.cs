namespace Unity.Notifications.Android;

public struct AndroidNotificationChannel
{
	public string Id { get; set; } = null;

	public string Name { get; set; } = null;

	public string Description { get; set; } = null;

	public Importance Importance { get; set; } = Importance.None;

	public bool CanBypassDnd { get; set; } = false;

	public bool CanShowBadge { get; set; } = false;

	public bool EnableLights { get; set; } = false;

	public bool EnableVibration { get; set; } = false;

	public long[] VibrationPattern { get; set; } = null;

	public LockScreenVisibility LockScreenVisibility { get; set; } = LockScreenVisibility.Private;

	public AndroidNotificationChannel(string id, string name, string description, Importance importance)
	{
	}
}
