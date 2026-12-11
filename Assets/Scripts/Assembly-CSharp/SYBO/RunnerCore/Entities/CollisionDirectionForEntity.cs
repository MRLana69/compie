using System;

namespace SYBO.RunnerCore.Entities
{
	[Flags]
	public enum CollisionDirectionForEntity
	{
		None = 0,
		Left = 1,
		Right = 2,
		All = -1
	}
}
