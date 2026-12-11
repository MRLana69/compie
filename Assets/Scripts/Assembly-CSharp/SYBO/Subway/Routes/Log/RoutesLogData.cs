using System;

namespace SYBO.Subway.Routes.Log
{
	[Serializable]
	public class RoutesLogData
	{
		private float _timeStamp;

		private RoutesLogType _routesLogType;

		private object[] _args;

		protected string _message;

		public float TimeStamp => 0f;

		public RoutesLogType RoutesLogType => RoutesLogType.NONE;

		public object[] Args => null;

		public string Message => null;

		public RoutesLogData(RoutesLogType pickupLogType, object[] args)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
