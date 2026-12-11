using UnityEngine;

namespace SYBO.Components.Analytics
{
	public class AccountCreatedEvent : BaseSessionEvent
	{
		[SerializeField]
		protected string _deviceID;

		[SerializeField]
		protected float _samplingKey;

		public string DeviceID => null;

		public float SamplingKey => 0f;

		public override string EventName => null;
	}
}
