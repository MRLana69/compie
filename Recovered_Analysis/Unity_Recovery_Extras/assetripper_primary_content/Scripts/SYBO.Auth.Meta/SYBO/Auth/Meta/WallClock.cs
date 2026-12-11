using System;

namespace SYBO.Auth.Meta;

public class WallClock : IAuthClock
{
	public DateTime NowUTC => default;
}
