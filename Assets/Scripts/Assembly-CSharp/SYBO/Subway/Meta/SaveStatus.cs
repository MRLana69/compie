namespace SYBO.Subway.Meta
{
	internal enum SaveStatus
	{
		None = -1,
		Idle = 0,
		Saving = 1,
		Failed = 2,
		Completed = 3,
		Retry = 4
	}
}
