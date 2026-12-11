using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

public sealed class Animation : Behaviour, IEnumerable
{
	private sealed class Enumerator : IEnumerator
	{
		private Animation m_Outer;

		private int m_CurrentIndex;

		public object Current => null;

		internal Enumerator(Animation outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public AnimationClip clip
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool playAutomatically
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public WrapMode wrapMode
	{
		get
		{
			return WrapMode.Default;
		}
		set
		{
		}
	}

	public bool isPlaying => false;

	// C# has no syntax for parameterized property 'Item'.
	public AnimationState get_Item(string name)
	{
		return null;
	}

	public bool animatePhysics
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[Obsolete]
	public bool animateOnlyIfVisible
	{
		[UnityEngine.Bindings.FreeFunction]
		get
		{
			return false;
		}
		[UnityEngine.Bindings.FreeFunction]
		set
		{
		}
	}

	public AnimationCullingType cullingType
	{
		get
		{
			return AnimationCullingType.AlwaysAnimate;
		}
		set
		{
		}
	}

	public Bounds localBounds
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public void Stop()
	{
	}

	public void Stop(string name)
	{
	}

	private void StopNamed(string name)
	{
	}

	public void Rewind()
	{
	}

	public void Rewind(string name)
	{
	}

	private void RewindNamed(string name)
	{
	}

	public void Sample()
	{
	}

	public bool IsPlaying(string name)
	{
		return false;
	}

	[ExcludeFromDocs]
	public bool Play()
	{
		return false;
	}

	public bool Play(PlayMode mode)
	{
		return false;
	}

	private bool PlayDefaultAnimation(PlayMode mode)
	{
		return false;
	}

	[ExcludeFromDocs]
	public bool Play(string animation)
	{
		return false;
	}

	public bool Play(string animation, PlayMode mode)
	{
		return false;
	}

	[ExcludeFromDocs]
	public void CrossFade(string animation)
	{
	}

	[ExcludeFromDocs]
	public void CrossFade(string animation, float fadeLength)
	{
	}

	public void CrossFade(string animation, float fadeLength, PlayMode mode)
	{
	}

	[ExcludeFromDocs]
	public void Blend(string animation)
	{
	}

	[ExcludeFromDocs]
	public void Blend(string animation, float targetWeight)
	{
	}

	public void Blend(string animation, float targetWeight, float fadeLength)
	{
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation, float fadeLength)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public AnimationState CrossFadeQueued(string animation, float fadeLength, QueueMode queue, PlayMode mode)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState PlayQueued(string animation)
	{
		return null;
	}

	[ExcludeFromDocs]
	public AnimationState PlayQueued(string animation, QueueMode queue)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public AnimationState PlayQueued(string animation, QueueMode queue, PlayMode mode)
	{
		return null;
	}

	public void AddClip(AnimationClip clip, string newName)
	{
	}

	[ExcludeFromDocs]
	public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame)
	{
	}

	public void AddClip(AnimationClip clip, string newName, int firstFrame, int lastFrame, bool addLoopFrame)
	{
	}

	public void RemoveClip(AnimationClip clip)
	{
	}

	public void RemoveClip(string clipName)
	{
	}

	private void RemoveClipNamed(string clipName)
	{
	}

	public int GetClipCount()
	{
		return 0;
	}

	[Obsolete]
	public bool Play(AnimationPlayMode mode)
	{
		return false;
	}

	[Obsolete]
	public bool Play(string animation, AnimationPlayMode mode)
	{
		return false;
	}

	public void SyncLayer(int layer)
	{
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal AnimationState GetState(string name)
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal AnimationState GetStateAtIndex(int index)
	{
		return null;
	}

	internal int GetStateCount()
	{
		return 0;
	}

	public AnimationClip GetClip(string name)
	{
		return null;
	}

	[SpecialName]
	private void get_localBounds_Injected(out Bounds ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localBounds_Injected(ref Bounds value)
	{
	}
}
