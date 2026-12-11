using UnityEngine.Video;

namespace SYBO.Subway
{
	public class VideoPlayerDataClip : VideoPlayerData
	{
		public VideoClip Clip;

		protected override void OnPreparePlayer(VideoPlayer player)
		{
		}

		public override void Destroy()
		{
		}
	}
}
