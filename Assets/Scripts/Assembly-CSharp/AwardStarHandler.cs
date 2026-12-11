using System.Collections;
using UnityEngine;

public class AwardStarHandler : MonoBehaviour
{
	[SerializeField]
	private Animation[] _stars;

	[SerializeField]
	private float minSecondsToNextAnim;

	[SerializeField]
	private float maxSecondsToNextAnim;

	[HideInInspector]
	public bool animeStars;

	public void ActivateStars()
	{
	}

	private IEnumerator AnimateStar(Animation starAnimation)
	{
		return null;
	}
}
