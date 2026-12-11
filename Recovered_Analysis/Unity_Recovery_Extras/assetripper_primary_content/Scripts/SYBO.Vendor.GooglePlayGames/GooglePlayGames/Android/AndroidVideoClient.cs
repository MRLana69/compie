using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Video;
using UnityEngine;

namespace GooglePlayGames.Android;

internal class AndroidVideoClient : IVideoClient
{
	private class OnCaptureOverlayStateListenerProxy : AndroidJavaProxy
	{
		private CaptureOverlayStateListener mListener;

		public OnCaptureOverlayStateListenerProxy(CaptureOverlayStateListener listener)
			: base((string)null)
		{
		}

		public void onCaptureOverlayStateChanged(int overlayState)
		{
		}

		private static VideoCaptureOverlayState FromVideoCaptureOverlayState(int overlayState)
		{
			return (VideoCaptureOverlayState)0;
		}
	}

	private AndroidJavaObject mVideosClient;

	private bool mIsCaptureSupported;

	public AndroidVideoClient(bool isCaptureSupported, AndroidJavaObject account)
	{
	}
}
