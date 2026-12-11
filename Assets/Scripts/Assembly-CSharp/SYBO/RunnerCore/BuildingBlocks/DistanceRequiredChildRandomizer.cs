using System.Collections.Generic;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class DistanceRequiredChildRandomizer : ChunkRandomizer
	{
		[SerializeField]
		private GameObject _uniqueFiller;

		[SerializeField]
		private GameObject _fallbackFiller;

		[SerializeField]
		private float _minimumDistance;

		[SerializeField]
		private float _initialRandomizedDistance;

		private string _nameKey;

		private static Dictionary<string, float> _lastPosPerName;

		private void Awake()
		{
		}

		public override void ApplyRandomizer(SyboRandom random)
		{
		}
	}
}
