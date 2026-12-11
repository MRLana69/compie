using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[Flags]
	public enum DataProtectionJobStatus
	{
		None = 0,
		AskForDeletion = 2,
		AskForDownload = 4
	}
}
