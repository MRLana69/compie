using System.Collections.Generic;
using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class BoundaryConfig : ScriptableObject
	{
		[SerializeField]
		public List<BoundaryTrackInfo> TrackInfos;

		[SerializeField]
		public List<BoundaryTransitionInfo> TransitionInfo;

		public BoundaryTrackInfo GetTrackInfo(BoundarySlotAssetType assetType)
		{
			return null;
		}

		public BoundaryTransitionInfo GetTransitionInfo(BoundarySlotAssetType assetType, TransitionType transitionType)
		{
			return null;
		}
	}
}
