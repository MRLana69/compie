using UnityEngine;

namespace SYBO.Subway
{
	public class ChunkTrackHandler : MonoBehaviour
	{
		[SerializeField]
		private TrackController[] _trackControllers;

		public void Refresh(TrackController previous, TrackController next)
		{
		}

		public void RefreshLast(TrackController previous, TrackController next)
		{
		}

		private void RefreshAtIndex(TrackController previous, TrackController next, int index)
		{
		}

		private bool PreviousHasShadow(int index, TrackController previous)
		{
			return false;
		}

		private bool NextHasShadow(int index, TrackController next)
		{
			return false;
		}
	}
}
