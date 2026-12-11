using System;

namespace SYBO.Subway.Meta
{
	[Flags]
	public enum MissionCondition
	{
		None = 0,
		Exactly = 1,
		SingleRun = 2,
		OnLeftLane = 4,
		OnMiddleLane = 8,
		OnRightLane = 0x10,
		WithJetpack = 0x20,
		WithMagnet = 0x40,
		WithPogoStick = 0x80,
		WithSneakers = 0x100,
		WithScoreBooster = 0x200,
		WithoutCoins = 0x400,
		WithoutJumps = 0x800,
		WithoutRolls = 0x1000,
		WithoutPowerups = 0x2000,
		WithoutScoreBooster = 0x4000,
		WhileInAir = 0x8000
	}
}
