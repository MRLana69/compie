using SYBO.CrossPromo.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.CrossPromo.Render;

public abstract class XpRenderer<T> : XPRendererBase where T : Object
{
	[SerializeField]
	private AspectRatioFitter _aspectRatioFitter;

	[SerializeField]
	private bool _autoPlay;

	private T _player;

	private RendererData<T> _currentData;

	public T Player => null;

	public void Initialize(RendererData<T> data)
	{
	}

	public override void Reset()
	{
	}

	protected void OnReadyForPlay(float aspectRatio)
	{
	}

	protected abstract void OnRendererPrepared();

	protected virtual void OnDestroy()
	{
	}
}
