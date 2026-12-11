using System;
using SYBO.Common.StateSystem;
using SYBO.Common.Utility;

namespace SYBO.Subway.StateSystem
{
	public class MonobehaviourScheduler : SubscribableMonobehaviour, IScheduler
	{
		public void RegisterUpdateHandler(Action handler)
		{
		}

		public void RegisterLateUpdateHandler(Action handler)
		{
		}
	}
}
