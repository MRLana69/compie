using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace SYBO.Common.Playables
{
	public class StoryboardTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			return default;
		}
	}
}
