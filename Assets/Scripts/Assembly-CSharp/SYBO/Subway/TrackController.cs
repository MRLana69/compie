using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class TrackController : SubwayEntity, IComparable<TrackController>
	{
		[SerializeField]
		private int _cellDepth;

		public float Depth => 0f;

		public float Position => 0f;

		public bool HasTracks { get; protected set; }

		public bool HasShadow { get; protected set; }

		public override void Enable()
		{
		}

		public override void Disable()
		{
		}

		public virtual void Prepare(bool hasTracks, bool hasShadow)
		{
		}

		public virtual void UpdateVariant(TrackController previous, TrackController next)
		{
		}

		public virtual void UpdateVariant(int variant)
		{
		}

		public virtual void Refresh(bool previousHasShadow, bool nextShadow)
		{
		}

		public int CompareTo(TrackController other)
		{
			return 0;
		}
	}
}
