using System;
using SYBO.Common;

namespace SYBO.Subway.State
{
	public class StateMachineConnection<TType> : IStateMachineConnection where TType : Enum
	{
		public readonly EventChannel Channel;

		public readonly TType FromType;

		public readonly TType ToType;

		public EventChannel EventChannel => null;

		public StateMachineConnection(EventChannel channel, TType fromType, TType toType)
		{
		}
	}
}
