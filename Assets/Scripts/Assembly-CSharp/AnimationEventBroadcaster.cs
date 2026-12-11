using System.Runtime.CompilerServices;
using UnityEngine;

public class AnimationEventBroadcaster : MonoBehaviour
{
	public delegate void SendPlayKeyframeAnimationDelegate(int soundIndex);

	[CompilerGenerated]
	private SendPlayKeyframeAnimationDelegate m_SendPlayKeyframeAnimation;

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

	private void PlayKeyframeAnimation(int soundIndex)
	{
	}
}
