using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterIdlesBundle : MonoBehaviour
{
	[Serializable]
	private class OutfitIdleAnimations
	{
		[SerializeField]
		[HideInInspector]
		private string OutfitIdentifier;

		public int OutfitIndex;

		public AnimationClip StartClip;

		public List<AnimationClip> Idles;
	}

	public AnimationClip StartClip;

	public List<AnimationClip> Idles;

	public List<AnimationClip> ExcludedCelebrationIdles;

	public List<AnimationClip> ExcludedGameOverIdles;

	[SerializeField]
	private List<OutfitIdleAnimations> _outfitIdles;

	public AnimationClip GetOutfitStartClip(int outfitIndex)
	{
		return null;
	}

	public List<AnimationClip> GetOutfitIdles(int outfitIndex)
	{
		return null;
	}
}
