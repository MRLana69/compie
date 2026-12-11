using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SYBO.Common.Playables
{
	[Serializable]
	public class StoryboardClip : PlayableAsset, ITimelineClipAsset
	{
		public StoryboardBehaviour template;

		public ClipCaps clipCaps => ClipCaps.None;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
		{
			return default;
		}
	}
}
