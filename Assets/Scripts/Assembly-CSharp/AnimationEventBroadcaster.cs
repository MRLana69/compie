using System.Runtime.CompilerServices;
using UnityEngine;

public class AnimationEventBroadcaster : MonoBehaviour
{
	public delegate void SendDoKeyframeAnimationDelegate(int soundIndex);

	public delegate void SendPlayKeyframeAnimationDelegate(int soundIndex);

	public delegate void SendSetAnimationSpeedEventDelegate(AnimationEvent animEvent);

	[CompilerGenerated]
	private SendDoKeyframeAnimationDelegate m_SendDoKeyframeAnimation;

	[CompilerGenerated]
	private SendPlayKeyframeAnimationDelegate m_SendPlayKeyframeAnimation;

	[CompilerGenerated]
	private SendSetAnimationSpeedEventDelegate m_SendSetAnimationSpeedEvent;

	public event SendDoKeyframeAnimationDelegate SendDoKeyframeAnimation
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

	public event SendPlayKeyframeAnimationDelegate SendPlayKeyframeAnimation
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

	public event SendSetAnimationSpeedEventDelegate SendSetAnimationSpeedEvent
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

	private void DoKeyframeAnimation(int soundIndex)
	{
	}

	private void PlayKeyframeAnimation(int soundIndex)
	{
	}

	private void SetAnimationSpeedEvent(AnimationEvent animEvent)
	{
	}
}
