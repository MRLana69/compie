using SYBO.Common;

namespace SYBO.Subway.State
{
	public interface IStateMachineConnection
	{
		EventChannel EventChannel { get; }
	}
}
