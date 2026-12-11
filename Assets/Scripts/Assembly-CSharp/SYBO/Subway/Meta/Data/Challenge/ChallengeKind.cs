using System;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	[Flags]
	public enum ChallengeKind
	{
		Daily = 1,
		Meter = 2,
		City = 4,
		None = 0x10000
	}
}
