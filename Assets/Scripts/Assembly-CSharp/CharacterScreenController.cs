using System.Collections.Generic;
using UnityEngine;

public class CharacterScreenController : MonoBehaviour
{
	private float _shadowFadeFactor;

	private float _characterFadeFactor;

	private AnimationClip _idleClip;

	public float _freeze;

	public bool _freezing;

	public bool _defreezing;

	private bool _wasFreezing;

	private bool _wasDefreezing;

	private Animation _animation;

	public AnimationState _idleState;

	private Renderer[] _renderers;

	private List<Material> _materials;

	private Material _shadowMaterial;

	private AvatarEyeAnimation _avatarEyeAnimation;

	private Color _overlayColor;

	public float Freeze
	{
		set
		{
		}
	}

	public void Initialize(AnimationClip idleClip, Shader characterShader, Shader outfitShader, float characterFadeFactor, float shadowFadeFactor)
	{
	}

	private void SetFreeze(float freeze)
	{
	}

	private void OnDestroy()
	{
	}
}
