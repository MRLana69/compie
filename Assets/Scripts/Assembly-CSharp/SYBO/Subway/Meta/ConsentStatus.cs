using System;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public enum ConsentStatus
	{
		Default = 0,
		NotAsked = 1,
		Given = 2,
		Refused = 3
	}
}
