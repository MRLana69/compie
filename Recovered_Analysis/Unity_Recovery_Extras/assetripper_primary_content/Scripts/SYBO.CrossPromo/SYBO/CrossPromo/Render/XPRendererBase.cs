using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.CrossPromo.Render;

public abstract class XPRendererBase : MonoBehaviour
{
	[CompilerGenerated]
	private Action m_OnLoaded;

	[CompilerGenerated]
	private Action<string> m_OnError;

	[CompilerGenerated]
	private Action<bool> m_OnPlaying;

	[CompilerGenerated]
	private Action m_OnReachedPlayEnd;

	public bool IsPlaying { get; private set; }

	public event Action OnLoaded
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

	public event Action<string> OnError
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

	public event Action<bool> OnPlaying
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

	public event Action OnReachedPlayEnd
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

	public abstract void Play();

	public abstract void Pause();

	public abstract void Reset();

	public abstract bool SupportsPlaying();

	public abstract void SetRendererMuted(bool muted);

	protected void OnRendererLoaded()
	{
	}

	protected void OnErrorReceived(string message)
	{
	}

	protected void OnRendererPlayStateChanged(bool isPlaying)
	{
	}

	protected void OnRendererFinishedPlaying()
	{
	}
}
