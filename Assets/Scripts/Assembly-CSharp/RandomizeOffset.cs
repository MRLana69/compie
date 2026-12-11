using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomizeOffset : MonoBehaviour
{
	[Serializable]
	public class RandomOffsetsData
	{
		public bool left;

		public bool mid;

		public bool right;
	}

	[SerializeField]
	private RandomOffsetsData randomOffsets;

	public static readonly string RandomOffsetsFieldName;

	private List<float> _offsets;

	public RandomOffsetsData RandomOffsets => null;

	private void OnEnable()
	{
	}

	public void ChooseRandomOffset()
	{
	}

	public void SetRandomOffsetsData(RandomOffsetsData newRandomOffsetsData)
	{
	}
}
