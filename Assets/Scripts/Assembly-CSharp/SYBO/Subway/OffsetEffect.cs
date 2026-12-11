using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class OffsetEffect : CacheBehavior
	{
		[SerializeField]
		private Vector3 _offsets;

		[SerializeField]
		private float _frequency;

		private Vector3 _startPos;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
