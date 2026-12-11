using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class TransformRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private Vector3 _offsetJitter;

		[SerializeField]
		private Vector3 _rotationJitter;

		private Vector3 _initialLocalPosition;

		private Quaternion _initialLocalRotation;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}

		private static Vector3 RandomJitter(Vector3 v)
		{
			return default;
		}

		public override void Initialize()
		{
		}
	}
}
