using System.Collections.Generic;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class MirrorRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private float _mirrorProbability;

		[SerializeField]
		private bool _inheritParentMirroring;

		private bool _mirrored;

		private List<IMirrorableCallback> _mirrorableCache;

		private string NameInChunk => null;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}
	}
}
