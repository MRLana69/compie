using UnityEngine;

public class AwardTierHelper : MonoBehaviour
{
	[SerializeField]
	private GameObject inactiveElementsParent;

	[SerializeField]
	private GameObject activeElement;

	[SerializeField]
	private GameObject inactiveHighlightElement;

	public void TierComplete(bool complete)
	{
	}

	public void TierNextComplete()
	{
	}
}
