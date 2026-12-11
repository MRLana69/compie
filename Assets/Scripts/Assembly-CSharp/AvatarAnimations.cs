using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AvatarAnimations : MonoBehaviour
{
	private SkinnedMeshRenderer _head;

	private Transform _blendshapeController;

	private Animation _target;

	[SerializeField]
	private List<AnimationClip> IdlesPopup;

	public bool Paused;

	public bool PlayIdleAnimations;

	private AnimationClip startClip;

	private List<AnimationClip> _idles;

	private AnimationClip _breath;

	private CharacterAssetsBundle currentCharacterBundle;

	private int _currentOutfitIndex;

	private bool usePopupIdles;

	private bool useStartClip;

	private IEnumerator animationRoutine;

	private float nextAnimationTime;

	private int _blendshapeCount;

	private int MinIdleTimes;

	private int MaxIdleTimes;

	private CharacterIdlesBundle _idlesBundle;

	public SkinnedMeshRenderer Head
	{
		set
		{
		}
	}

	public Transform BlendshapeController
	{
		set
		{
		}
	}

	public Animation Target
	{
		set
		{
		}
	}

	public void Initialize(CharacterAssetsBundle characterAssetsBundle, int outfitIndex)
	{
	}

	private Animation FindAnimationInParent(GameObject current)
	{
		return null;
	}

	public static float NormalizeBlendShape(float value)
	{
		return 0f;
	}

	public float GetBlendShapeValue(int index)
	{
		return 0f;
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}

	private void ClearBundleAnimation()
	{
	}

	public void StartIdleAnimations()
	{
	}

	public void StartCustomAnimations(AnimationClip[] animationClips, bool useUnscaledTime)
	{
	}

	public void StartIdlePopupAnimations()
	{
	}

	public void StopIdleAnimations()
	{
	}

	public void PauseIdleAnimations()
	{
	}

	public void ResumeIdleAnimations()
	{
	}

	private IEnumerator PlayAnimationsInOrder(AnimationClip[] animationClips, bool useUnscaledTime)
	{
		return null;
	}

	private IEnumerator Play()
	{
		return null;
	}
}
