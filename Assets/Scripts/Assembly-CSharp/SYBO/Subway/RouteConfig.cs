using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class RouteConfig : ScriptableObject
	{
		[SerializeField]
		private Scheduler _scheduler;

		[SerializeField]
		private ToggleInt _forceSeed;

		[SerializeField]
		private ConstraintPair _forceConstraints;

		public Scheduler Scheduler => null;

		public int Seed => 0;

		public bool IsSeedForced => false;

		public ConstraintPair Constraints => null;

		public void OverrideSeed(int seed)
		{
		}
	}
}
