using SYBO.Subway.AssetManagement;
using UnityEngine.Video;

namespace SYBO.Subway
{
	public class VideoPlayerDataAddressable : VideoPlayerData
	{
		public string AssetPath;

		private AbstractAssetLoader<VideoClip> _loader;

		private VideoPlayer _player;

		protected override void OnPreparePlayer(VideoPlayer player)
		{
		}

		private void OnVideoLoaded(VideoClip video)
		{
		}

		public override void Destroy()
		{
		}
	}
}
