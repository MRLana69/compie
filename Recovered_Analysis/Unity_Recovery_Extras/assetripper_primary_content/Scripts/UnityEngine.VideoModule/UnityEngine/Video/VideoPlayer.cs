using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine.Video;

[UnityEngine.Scripting.RequiredByNativeCode]
public sealed class VideoPlayer : Behaviour
{
	public delegate void EventHandler(VideoPlayer source);

	public delegate void ErrorEventHandler(VideoPlayer source, string message);

	public delegate void FrameReadyEventHandler(VideoPlayer source, long frameIdx);

	public delegate void TimeEventHandler(VideoPlayer source, double seconds);

	[CompilerGenerated]
	private EventHandler m_prepareCompleted;

	[CompilerGenerated]
	private EventHandler m_loopPointReached;

	[CompilerGenerated]
	private EventHandler m_started;

	[CompilerGenerated]
	private EventHandler m_frameDropped;

	[CompilerGenerated]
	private ErrorEventHandler m_errorReceived;

	[CompilerGenerated]
	private EventHandler m_seekCompleted;

	[CompilerGenerated]
	private TimeEventHandler m_clockResyncOccurred;

	[CompilerGenerated]
	private FrameReadyEventHandler m_frameReady;

	public VideoSource source
	{
		get
		{
			return VideoSource.VideoClip;
		}
		set
		{
		}
	}

	public string url
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public VideoClip clip
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public VideoRenderMode renderMode
	{
		get
		{
			return VideoRenderMode.CameraFarPlane;
		}
		set
		{
		}
	}

	public Camera targetCamera
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public RenderTexture targetTexture
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Renderer targetMaterialRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string targetMaterialProperty
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public VideoAspectRatio aspectRatio
	{
		get
		{
			return VideoAspectRatio.NoScaling;
		}
		set
		{
		}
	}

	public float targetCameraAlpha
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Video3DLayout targetCamera3DLayout
	{
		get
		{
			return Video3DLayout.No3D;
		}
		set
		{
		}
	}

	public Texture texture => null;

	public bool isPrepared => false;

	public bool waitForFirstFrame
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool playOnAwake
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isPlaying => false;

	public bool isPaused => false;

	public bool canSetTime => false;

	public double time
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public long frame
	{
		get
		{
			return 0L;
		}
		set
		{
		}
	}

	public double clockTime => 0.0;

	public bool canStep => false;

	public bool canSetPlaybackSpeed => false;

	public float playbackSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool isLooping
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool canSetTimeSource => false;

	public VideoTimeSource timeSource
	{
		get
		{
			return VideoTimeSource.AudioDSPTimeSource;
		}
		set
		{
		}
	}

	public VideoTimeReference timeReference
	{
		get
		{
			return VideoTimeReference.Freerun;
		}
		set
		{
		}
	}

	public double externalReferenceTime
	{
		get
		{
			return 0.0;
		}
		set
		{
		}
	}

	public bool canSetSkipOnDrop => false;

	public bool skipOnDrop
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ulong frameCount => 0uL;

	public float frameRate => 0f;

	public double length => 0.0;

	public uint width => 0u;

	public uint height => 0u;

	public uint pixelAspectRatioNumerator => 0u;

	public uint pixelAspectRatioDenominator => 0u;

	public ushort audioTrackCount => 0;

	public static ushort controlledAudioTrackMaxCount => 0;

	public ushort controlledAudioTrackCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public VideoAudioOutputMode audioOutputMode
	{
		get
		{
			return VideoAudioOutputMode.None;
		}
		set
		{
		}
	}

	public bool canSetDirectAudioVolume => false;

	public bool sendFrameReadyEvents
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public event EventHandler prepareCompleted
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

	public event EventHandler loopPointReached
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

	public event EventHandler started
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

	public event EventHandler frameDropped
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

	public event ErrorEventHandler errorReceived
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

	public event EventHandler seekCompleted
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

	public event TimeEventHandler clockResyncOccurred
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

	public event FrameReadyEventHandler frameReady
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

	public void Prepare()
	{
	}

	public void Play()
	{
	}

	public void Pause()
	{
	}

	public void Stop()
	{
	}

	public void StepForward()
	{
	}

	public string GetAudioLanguageCode(ushort trackIndex)
	{
		return null;
	}

	public ushort GetAudioChannelCount(ushort trackIndex)
	{
		return 0;
	}

	public uint GetAudioSampleRate(ushort trackIndex)
	{
		return 0u;
	}

	private ushort GetControlledAudioTrackCount()
	{
		return 0;
	}

	private void SetControlledAudioTrackCount(ushort value)
	{
	}

	public void EnableAudioTrack(ushort trackIndex, bool enabled)
	{
	}

	public bool IsAudioTrackEnabled(ushort trackIndex)
	{
		return false;
	}

	public float GetDirectAudioVolume(ushort trackIndex)
	{
		return 0f;
	}

	public void SetDirectAudioVolume(ushort trackIndex, float volume)
	{
	}

	public bool GetDirectAudioMute(ushort trackIndex)
	{
		return false;
	}

	public void SetDirectAudioMute(ushort trackIndex, bool mute)
	{
	}

	public AudioSource GetTargetAudioSource(ushort trackIndex)
	{
		return null;
	}

	public void SetTargetAudioSource(ushort trackIndex, AudioSource source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokePrepareCompletedCallback_Internal(VideoPlayer source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeFrameReadyCallback_Internal(VideoPlayer source, long frameIdx)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeLoopPointReachedCallback_Internal(VideoPlayer source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeStartedCallback_Internal(VideoPlayer source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeFrameDroppedCallback_Internal(VideoPlayer source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeErrorReceivedCallback_Internal(VideoPlayer source, string errorStr)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeSeekCompletedCallback_Internal(VideoPlayer source)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokeClockResyncOccurredCallback_Internal(VideoPlayer source, double seconds)
	{
	}
}
