using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StarSparkleRandomizer : MonoBehaviour
{
	private const int MINIMUM_WAIT_TIME = 1;

	private const int MAXIMUM_WAIT_TIME = 3;

	[SerializeField]
	private List<StarSparkler> _stars;

	private Coroutine _sparkleCoroutine;

	private int _lastStarSparkledIndex;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private IEnumerator Sparkle()
	{
		return null;
	}

	private void ResetAlphas()
	{
	}
}
