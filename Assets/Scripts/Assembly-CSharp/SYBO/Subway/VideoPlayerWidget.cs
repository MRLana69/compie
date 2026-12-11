using System;
using System.Runtime.CompilerServices;
using SYBO.Components.UI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SYBO.Subway
{
	public class VideoPlayerWidget : MonoBehaviour
	{
		[CompilerGenerated]
		private Action m_OnVideoClick;

		[CompilerGenerated]
		private Action m_OnVideoPrepared;

		[SerializeField]
		private VideoPlayer _videoPlayer;

		[SerializeField]
		private RawImage _videoRawImage;

		[SerializeField]
		private SYBOButton _videoButton;

		[SerializeField]
		private AspectRatioFitter _aspectFitter;

		[SerializeField]
		private int _renderTextureSize;

		[SerializeField]
		private bool _autoPlay;

		private RenderTexture _loadedRenderTexture;

		private VideoPlayerData _currentData;

		public event Action OnVideoClick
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

		public event Action OnVideoPrepared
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

		private void Awake()
		{
		}

		private void OnFocusChanged(bool hasFocus)
		{
		}

		private void VideoPrepared(VideoPlayer source)
		{
		}

		public void Initialize(VideoPlayerData data)
		{
		}

		private void OnPlayerPrepared()
		{
		}

		private void VideoClicked()
		{
		}

		public void PlayVideo()
		{
		}

		public void StopVideo()
		{
		}

		public void PauseVideo()
		{
		}

		private RenderTexture CreateRenderTexture()
		{
			return null;
		}

		private void OverrideIsMuted(bool forceMuted)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
