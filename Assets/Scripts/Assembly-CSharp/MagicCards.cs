using System.Collections;
using UnityEngine;

public class MagicCards : CharacterCustomizationProp
{
	[SerializeField]
	private Renderer _card1;

	[SerializeField]
	private Renderer _card2;

	[SerializeField]
	private Renderer _card3;

	[SerializeField]
	private Renderer _card4;

	private CharacterRig _characterRig;

	[SerializeField]
	private string _requiredAnimationName;

	public override void Initialize(CharacterRig characterRig, bool alternateSetup)
	{
	}

	private IEnumerator Play()
	{
		return null;
	}
}
