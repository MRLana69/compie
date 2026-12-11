using SYBO.Subway.Pickups;
using UnityEngine;

namespace SYBO.Subway.StateSystem.States.Settings
{
	public class HeadstartStateSettings : ScriptableSingleton<HeadstartStateSettings>
	{
		[SerializeField]
		private float _turboHeadstart1FlyHeight;

		[SerializeField]
		private float _turboHeadstart2FlyHeight;

		[SerializeField]
		private PickupType[] _pickupTypes;

		[SerializeField]
		private float _megaHeadstartFOVIncrease;

		[SerializeField]
		private float _fovTransitionTime;

		public float TurboHeadstart1FlyHeight => 0f;

		public float TurboHeadstart2FlyHeight => 0f;

		public PickupType[] PickupTypes => null;

		public float MegaHeadstartFOVIncrease => 0f;

		public float FovTransitionTime => 0f;
	}
}
