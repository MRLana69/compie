using System.Collections;
using UnityEngine;

public class BubbleEvent : CharacterCustomizationProp
{
	private Animation _animation;

	[SerializeField]
	private float randomMax;

	[SerializeField]
	private float randomMin;

	public override void Initialize(CharacterRig characterRig, bool alternateSetup)
	{
	}

	private IEnumerator BlowBubbles()
	{
		return null;
	}
}
