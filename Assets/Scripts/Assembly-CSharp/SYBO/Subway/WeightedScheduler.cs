using System;
using System.Collections.Generic;
using SYBO.Common;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class WeightedScheduler : Scheduler
	{
		[Serializable]
		public class SpawnEntry : IWeightedElement
		{
			public SectionConfig Section;

			public int Weight;

			public float MinimumZ;

			public float MaximumZ;

			public float RequestedZ;

			int IWeightedElement.Weight => 0;
		}

		[SerializeField]
		private List<SpawnEntry> _entries;

		[SerializeField]
		private SectionConfig _introSection;

		[SerializeField]
		private SectionConfig _tutorialSection;

		[SerializeField]
		private SectionConfig _fallbackSection;

		[SerializeField]
		private SectionConfig _landingSection;

		[SerializeField]
		private EventChannelFloat _scheduleLandingEvent;

		[SerializeField]
		private float _minimumRepeatDistance;

		private List<SpawnEntry> _entryPool;

		private List<SpawnEntry> _entryQueue;

		private Dictionary<SectionConfig, float> _lastSpawnEndPositions;

		public override void Reset()
		{
		}

		public override void OnPrepare(SyboRandom random)
		{
		}

		private void HandleOnLandingScheduled(float pos)
		{
		}

		public override bool HasQueuedSection()
		{
			return false;
		}

		public override SectionConfig GetNextSection(int distance, SyboRandom random, out float requestedPosition)
		{
			requestedPosition = default;
			return null;
		}

		public override List<Chunk> GetAllChunkPrefabs()
		{
			return null;
		}

		private SpawnEntry ChooseFromList(List<SpawnEntry> entryList, int position, SyboRandom random)
		{
			return null;
		}
	}
}
