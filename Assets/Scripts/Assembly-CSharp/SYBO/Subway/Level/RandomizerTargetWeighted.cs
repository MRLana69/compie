using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class RandomizerTargetWeighted : Selector
	{
		[SerializeField]
		private List<TargetWeightPair> _targetWeights;

		private float _weightSum;

		protected override void Initialize()
		{
		}

		public override void PerformSelection(List<GameObject> objectsToVisit)
		{
		}
	}
}
