using System.Collections;
using UnityEngine;

public class FanFoldOut : CharacterCustomizationProp
{
	[SerializeField]
	private float _flipTime;

	[SerializeField]
	private Renderer _foldIn;

	[SerializeField]
	private Renderer _foldOut;

	[SerializeField]
	private string _requiredAnimationName;

	private CharacterRig _characterRig;

	public override void Initialize(CharacterRig characterRig, bool alternateSetup)
	{
	}

	private IEnumerator Play()
	{
		return null;
	}
}
