using System.Collections.Generic;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	public class WeightedChildRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private float _activationProbability;

		[SerializeField]
		private List<WeightedChild> _children;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}

		public override void Initialize()
		{
		}
	}
}
