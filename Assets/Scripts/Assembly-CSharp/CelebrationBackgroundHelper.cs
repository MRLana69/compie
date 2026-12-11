using UnityEngine;

public class CelebrationBackgroundHelper : MonoBehaviour
{
	public Transform backgroundRoot;

	public Transform celebrationCloner;

	private bool shouldRotate;

	[SerializeField]
	private AnimationCurve _bragCelebrationAnimationCurve;

	public bool visible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public void Hide()
	{
	}

	public void Show(Quaternion rotation, bool shouldAnimateStripes, bool shouldRotateBackground)
	{
	}

	public void SetParticleAnimationSpeed(float speed)
	{
	}

	public void InvertParticlesDirection(bool invert)
	{
	}

	public float GetBragCelebrationAnimationCurveValue(float pos)
	{
		return 0f;
	}

	private void Update()
	{
	}
}
