using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class SmoothLayerWeightSetter : MonoBehaviour
	{
		[SerializeField]
		private float _smoothTime;

		[SerializeField]
		private float _snappingThreshold;

		private Dictionary<int, SmoothFloat> _weights;

		private Animator _animator;

		private List<int> _finishedTransitions;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		public void SetWeight(int layerIndex, float weight)
		{
		}

		public void SetWeight(int layerIndex, float weight, float duration)
		{
		}
	}
}
