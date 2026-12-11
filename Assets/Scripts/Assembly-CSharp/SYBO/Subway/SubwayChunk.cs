using System;
using System.Collections.Generic;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	public class SubwayChunk : Chunk, IComparable<SubwayChunk>
	{
		[HideInInspector]
		public List<TrackController> Tracks;

		[SerializeField]
		private ChunkTrackHandler _trackHandler;

		public ThemeConfig ThemeConfig { get; private set; }

		public List<SubwayEntity> Entities { get; }

		public BoundarySlotAssetType LastBoundaryType { get; private set; }

		public SectionConfig OwningSection { get; private set; }

		public bool GraphicsSpawned { get; private set; }

		protected override void Awake()
		{
		}

		public void Prepare(SyboRandom random, ThemeConfig themeConfig, SectionConfig owningSection)
		{
		}

		private void HandleOnGraphicsSpawned(Chunk chunk)
		{
		}

		public override void Spawn()
		{
		}

		public override void Despawn()
		{
		}

		public BoundaryTrackInfo GetBoundaryInfoAt(float depth)
		{
			return null;
		}

		private void PrepareTrack(TrackController track)
		{
		}

		public void RefreshTracks()
		{
		}

		private TrackController GetPreviousTrackController(int index)
		{
			return null;
		}

		private TrackController GetNextTrackController(int index)
		{
			return null;
		}

		public void RefreshFinalTrack()
		{
		}

		private void ComputeTracksInternal()
		{
		}

		private void HandleBoundarySpawned(BoundarySlotAssetType boundaryType, Vector3 position)
		{
		}

		private void SpawnEntites()
		{
		}

		private void DespawnEntites()
		{
		}

		public int CompareTo(SubwayChunk other)
		{
			return 0;
		}
	}
}
