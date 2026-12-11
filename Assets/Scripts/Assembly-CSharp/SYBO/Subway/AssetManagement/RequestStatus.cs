namespace SYBO.Subway.AssetManagement
{
	public enum RequestStatus
	{
		Idle = 0,
		WaitingForLoadingSlot = 1,
		Loading = 2,
		Completed = 3,
		Failed = 4
	}
}
