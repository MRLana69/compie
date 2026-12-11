using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace SYBO.CrossPromo.Render;

public class VideoXpRenderer : XpRenderer<VideoPlayer>
{
	[SerializeField]
	private RawImage _rawImage;

	[SerializeField]
	private int _renderTextureSize;

	private RenderTexture _loadedRenderTexture;

	private bool _isSoundsMuted;

	private bool _isPaused;

	private void Awake()
	{
	}

	public override void Play()
	{
	}

	public override void Pause()
	{
	}

	public override bool SupportsPlaying()
	{
		return false;
	}

	public override void SetRendererMuted(bool muted)
	{
	}

	public void StopVideo()
	{
	}

	public override void Reset()
	{
	}

	protected override void OnRendererPrepared()
	{
	}

	protected override void OnDestroy()
	{
	}

	private void PlayerOnPrepareCompleted(VideoPlayer source)
	{
	}

	private void PlayerOnErrorReceived(VideoPlayer source, string message)
	{
	}

	private void PlayerOnLoopPointReached(VideoPlayer source)
	{
	}

	private void PlayerOnStarted(VideoPlayer source)
	{
	}

	private RenderTexture CreateRenderTexture()
	{
		return null;
	}

	private void PauseInternal()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}
}
