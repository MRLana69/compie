using System.Collections;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class BlockRaiser : MonoBehaviour
	{
		[SerializeField]
		private float _raiseDuration;

		private Block _block;

		private float _targetY;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private IEnumerator DoRaise()
		{
			return null;
		}
	}
}
