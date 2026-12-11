using System;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class GroupActivationRandomizer : ChunkRandomizer
	{
		[Serializable]
		private class Group : IWeightedElement
		{
			public int Weight;

			public GameObject[] GameObjects;

			int IWeightedElement.Weight => 0;
		}

		[SerializeField]
		private Group[] _groups;

		public override void ApplyRandomizer(SyboRandom random)
		{
		}

		public override void Initialize()
		{
		}
	}
}
