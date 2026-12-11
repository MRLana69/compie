using SYBO.CrossPromo.Loaders;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.CrossPromo.Render;

public class ImageXpRenderer : XpRenderer<ImageLoader>
{
	[SerializeField]
	private RawImage _rawImage;

	private void Awake()
	{
	}

	public override bool SupportsPlaying()
	{
		return false;
	}

	public override void Play()
	{
	}

	public override void Pause()
	{
	}

	public override void SetRendererMuted(bool muted)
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

	private void PlayerOnPrepareCompleted(ImageLoader source)
	{
	}
}
