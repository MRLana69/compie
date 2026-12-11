using System;
using UnityEngine;

public class PropBlendShapeController : MonoBehaviour
{
	[Serializable]
	private class BlendShapeLink
	{
		public int BlendShapeIndex;

		public int BlendShapeControllerIndex;
	}

	[SerializeField]
	private BlendShapeLink[] _blendShapeLinks;

	private SkinnedMeshRenderer _renderer;

	private AvatarAnimations _avatarAnimations;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private AvatarAnimations GetAvatarAnimationsInAncestors(Transform transform)
	{
		return null;
	}
}
