using System;
using UnityEngine;

namespace SYBO.Subway.Level
{
	[Serializable]
	public class TargetWeightPair
	{
		[SerializeField]
		private GameObject _target;

		[SerializeField]
		private float _weight;

		public GameObject Target => null;

		public float Weight => 0f;
	}
}
