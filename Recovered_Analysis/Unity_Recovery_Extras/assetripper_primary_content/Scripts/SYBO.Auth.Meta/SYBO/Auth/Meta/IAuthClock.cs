using System;

namespace SYBO.Auth.Meta;

public interface IAuthClock
{
	DateTime NowUTC { get; }
}
