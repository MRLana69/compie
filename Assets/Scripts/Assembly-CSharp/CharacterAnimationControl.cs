using UnityEngine;

public class CharacterAnimationControl : MonoBehaviour
{
	[SerializeField]
	private AnimationClip _runAnimation;

	[SerializeField]
	private AnimationClip[] _alternateRunAnimations;

	private Animation _animationComponent;

	private AnimationClip _currentAnimation;

	public AnimationClip[] AlternateRunAnimations => null;

	public void Play()
	{
	}

	public void Speed(float speed)
	{
	}
}
