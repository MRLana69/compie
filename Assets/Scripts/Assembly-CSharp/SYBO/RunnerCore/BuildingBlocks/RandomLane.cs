using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class RandomLane : ChunkRandomizer
	{
		[SerializeField]
		private bool _left;

		[SerializeField]
		private bool _middle;

		[SerializeField]
		private bool _right;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}
	}
}
