using UnityEngine;

namespace SYBO.Subway.Placeholders
{
	public class MovingTrainPlaceholder : Placeholder
	{
		[SerializeField]
		private float _speed;

		public float Speed => 0f;

		protected override Transform InitializeSpawnedInstance(Transform objectTransform, string newName)
		{
			return null;
		}

		public void OnDrawGizmos()
		{
		}
	}
}
