using UnityEngine;

public class AnimationSpeedRandomizer : MonoBehaviour
{
	[SerializeField]
	private Animation _animation;

	[SerializeField]
	private float _minAnimationSpeed;

	[SerializeField]
	private float _maxAnimationSpeed;

	private void OnEnable()
	{
	}
}
