using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	public class TrackControllerDynamic : TrackController
	{
		[SerializeField]
		private ChunkAssetPlacer _leftLane;

		[SerializeField]
		private ChunkAssetPlacer _middleLane;

		[SerializeField]
		private ChunkAssetPlacer _rightLane;

		[SerializeField]
		private ThemedAssetType _trackedAssetType;

		private ThemedTrack _leftTrack;

		private ThemedTrack _middleTrack;

		private ThemedTrack _rightTrack;

		private void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		private void SetupLeftTrack()
		{
		}

		private void SetupMiddleTrack()
		{
		}

		private void SetupRightTrack()
		{
		}

		private void SetupThemedTrack(ChunkAssetPlacer assetPlacer, out ThemedTrack themedTrack)
		{
			themedTrack = null;
		}

		public override void Refresh(bool previousHasShadow, bool nextHasShadow)
		{
		}

		private bool IsDoneInitializing()
		{
			return false;
		}

		private void SetAll(TrackType trackType)
		{
		}

		private void SetOne(bool hasShadow, bool previousHasShadow, bool nextHasShadow, ThemedTrack themedTrack, ChunkAssetPlacer chunkAssetPlacer)
		{
		}

		private TrackType GetTrackType(bool hasShadow, bool previousHasShadow, bool nextHasShadow, bool showTracks)
		{
			return TrackType.Invisible;
		}

		private bool ShowTracks(ThemedAssetType assetType)
		{
			return false;
		}
	}
}
