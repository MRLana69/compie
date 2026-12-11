using System;
using System.Collections.Generic;
using UnityEngine;

public class HoverboardRendering : MonoBehaviour
{
	[Serializable]
	public class AbilityAnimationList
	{
		public Hoverboard.BoardAbility ability;

		public bool prio;

		public AnimationClip defaultHoverboardAnimation;

		public AnimationPair[] runAnimations;

		public AnimationPair[] landAnimations;

		public AnimationPair[] jumpAnimations;

		public AnimationPair[] hangtimeAnimations;

		public AnimationPair[] rollAnimations;

		public AnimationPair[] dodgeLeftAnimations;

		public AnimationPair[] dodgeRightAnimations;

		public AnimationPair[] grindAnimations;

		public AnimationPair[] grindLandAnimations;

		public AnimationPair[] getOnBoardAnimations;
	}

	[Serializable]
	public class AnimationStringPair
	{
		public string characterAnimation;

		public string hoverboardAnimation;
	}

	[Serializable]
	public class AnimationPair
	{
		public AnimationClip characterAnimationClip;

		public AnimationClip hoverboardAnimationClip;
	}

	[OptionalField]
	public AnimationClip defaultHoverboardAnimation;

	public AnimationPair[] runAnimations;

	public AnimationPair[] landAnimations;

	public AnimationPair[] jumpAnimations;

	public AnimationPair[] hangtimeAnimations;

	public AnimationPair[] rollAnimations;

	public AnimationPair[] dodgeLeftAnimations;

	public AnimationPair[] dodgeRightAnimations;

	public AnimationPair[] grindAnimations;

	public AnimationPair[] grindLandAnimations;

	public AnimationPair[] getOnBoardAnimations;

	public AbilityAnimationList[] abilityAnimationLists;

	private bool hasInitializedAnimationSounds;

	public void Initialize(Animation avatarAnimation, Animation hoverboardAnimation, AbilityAnimationList defaultAbilityAnimationLists, List<AnimationClip> addedClipsList, Hoverboard.BoardAbility[] abilities)
	{
	}

	private List<string> GetNamesAddAnimationClips(AnimationPair[] abilityPairs, AnimationPair[] pairs, Animation avaterAnimation, Animation hoverboardAnimation, List<AnimationClip> addedClipsList)
	{
		return null;
	}

	private void AddClipsToAnimationComp(Animation animation, AnimationClip clip, List<AnimationClip> addedClipsList)
	{
	}
}
