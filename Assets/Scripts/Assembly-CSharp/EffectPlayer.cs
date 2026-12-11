using System.Collections.Generic;
using UnityEngine;

public class EffectPlayer : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> _effectList;

	[SerializeField]
	private float _delay;

	[SerializeField]
	private float _duration;

	[SerializeField]
	private float _maxDuration;

	[SerializeField]
	private float _minimumRotation;

	[SerializeField]
	private float _maximumRotation;

	[SerializeField]
	private bool _doLoop;

	private int _loopFrame;

	[SerializeField]
	private bool _doRandomizeStartingIndex;

	private float _currentDelay;

	private int _currentIndex;

	private float _currentWait;

	private int _startingIndex;

	private float _selectedDuration;

	public int LoopFrame
	{
		set
		{
		}
	}

	public float Duration => 0f;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Reset()
	{
	}

	private void Toggle(GameObject gameObject, bool toggle)
	{
	}

	private void SetActiveIndex(int index)
	{
	}

	private void Update()
	{
	}
}
