using UnityEngine;

namespace SYBO.Common.Components
{
	public class SetActiveComponent : MonoBehaviour
	{
		[SerializeField]
		private bool _toggleActiveValue;

		[SerializeField]
		private Timing _toggleActiveTiming;

		protected void Awake()
		{
		}

		protected void Start()
		{
		}

		protected void CheckTiming(Timing currentUnityTiming)
		{
		}
	}
}
