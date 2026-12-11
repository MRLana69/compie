using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class RandomChildRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private float _activationProbability;

		private GameObject[] _children;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}

		public override void Initialize()
		{
		}
	}
}
