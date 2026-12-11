using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class ActivationRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private float _activationProbability;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}

		public override void Initialize()
		{
		}
	}
}
