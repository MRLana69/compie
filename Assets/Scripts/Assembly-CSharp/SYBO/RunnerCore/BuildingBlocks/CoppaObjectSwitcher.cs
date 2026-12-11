using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class CoppaObjectSwitcher : ChunkRandomizer
	{
		[SerializeField]
		private GameObject _aboveAge;

		[SerializeField]
		private GameObject _underAge;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}
	}
}
