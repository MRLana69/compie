using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Ads
{
	public class DebugAdGUI : MonoBehaviour
	{
		private const int DEFAULT_CLOSE_BUTTON_SIZE = 60;

		private const int VIDEO_LENGTH = 5;

		private const int DEFAULT_TEXT_FONT_SIZE = 20;

		private bool _showVideo;

		private bool _showInterstitial;

		private string _adProvider;

		private float _timeLeftForVideo;

		private int _closeButtonSize;

		private GUIStyle _interstitialGuiStyle;

		private GUIStyle _videoGuiStyle;

		[CompilerGenerated]
		private Action m_finishedWatchingVideo;

		[CompilerGenerated]
		private Action<AdType> m_dismissedAd;

		public AdCacheSlotInfo adCacheSlotInfo { get; private set; }

		public AdLocationInfo adLocationInfo { get; private set; }

		public event Action finishedWatchingVideo
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action<AdType> dismissedAd
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		[UsedImplicitly]
		private void Awake()
		{
		}

		private void SetupInterstitialGuiStyle(GUIStyle baseGuiStyle)
		{
		}

		private void SetupVideoGuiStyle(GUIStyle baseGuiStyle)
		{
		}

		public void SetGuiProperties(int closeButtonSize, int textFontSize)
		{
		}

		public void ShowInterstitial(AdCacheSlotInfo adSlot, AdLocationInfo adLocation, string adProvider)
		{
		}

		public void ShowVideo(AdCacheSlotInfo adSlot, AdLocationInfo adLocation, string adProvider)
		{
		}

		[UsedImplicitly]
		private void OnGUI()
		{
		}

		private Texture2D MakeTexture(int width, int height, Color color)
		{
			return null;
		}

		private bool CloseButton()
		{
			return false;
		}
	}
}
