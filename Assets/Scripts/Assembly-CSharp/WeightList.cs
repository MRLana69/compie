using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class WeightList
{
	[Serializable]
	public class WeightEntry
	{
		public Transform Transform;

		public Vector2 Weight;

		public WeightEntry(Transform transform, Vector2 weight)
		{
		}

		public WeightEntry(Transform transform)
		{
		}
	}

	[SerializeField]
	private List<WeightEntry> _entries;

	public List<WeightEntry> Entries => null;

	public List<Vector2> CalculateProportionalWeights()
	{
		return null;
	}

	private bool WeightEntryExists(Transform transform)
	{
		return false;
	}

	private void AddWeightEntry(Transform transform)
	{
	}

	public Vector2 WeightForTransform(Transform transform)
	{
		return default;
	}

	public void SyncList(Transform layout)
	{
	}
}
