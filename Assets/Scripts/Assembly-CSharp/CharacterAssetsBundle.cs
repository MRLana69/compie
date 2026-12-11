using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAssetsBundle : MonoBehaviour
{
	[Serializable]
	private class OutfitBreathAnimation
	{
		[SerializeField]
		[HideInInspector]
		private string OutfitIdentifier;

		public int OutfitIndex;

		public AnimationClip Breath;
	}

	public Mesh MainMesh;

	public Mesh HeadMesh;

	public int EyeMaterialID;

	public bool AnimatedEyesHaveDoubleMaterial;

	public AvatarEyeAnimation _avatarEyeAnimation;

	public AnimationClip Breath;

	public AnimationClip ScrollbarPose;

	public AnimationClip ScrollbarHeadPose;

	public AnimationClip EventScreenPose;

	public AnimationClip NameEventScreenIdle;

	public bool UseCustomEventScreenIdle;

	[SerializeField]
	private List<OutfitBreathAnimation> _outfitBreathAnimations;

	public AnimationClip GetOutfitBreatheOrNull(int outfitIndex)
	{
		return null;
	}
}
