using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public abstract class ChunkRandomizer : MonoBehaviour
	{
		public virtual void Initialize()
		{
		}

		public abstract void ApplyRandomizer(SyboRandom random);
	}
}
