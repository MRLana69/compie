using System;
using UnityEngine.Video;

namespace SYBO.Subway
{
	public abstract class VideoPlayerData
	{
		private Action _callback;

		public void PreparePlayer(VideoPlayer player, Action callback)
		{
		}

		protected void OnPlayerPrepared()
		{
		}

		protected abstract void OnPreparePlayer(VideoPlayer player);

		public virtual void Destroy()
		{
		}
	}
}
