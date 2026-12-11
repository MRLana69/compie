using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CurveSpawner : Spawner
	{
		private const string MenuName = "CurveSpawner";

		[SerializeField]
		private Curve _curve;

		[SerializeField]
		private int _baseNumItems;

		[SerializeField]
		private bool _scaleWithSpeed;

		[SerializeField]
		private bool _repositionWithSpeed;

		[SerializeField]
		private float _scaleT;

		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private bool _isInAir;

		private CharacterMotor CharacterMotor => null;

		private int NumberOfItems => 0;

		public override void Spawn(Vector3 position, Transform parent, MonoBehaviour coroutineRunner = null)
		{
		}

		public override void DrawGizmos(Vector3 position)
		{
		}

		public override void DrawGizmosSelected(Vector3 position)
		{
		}

		private void DrawGizmos(Vector3 position, float size)
		{
		}

		public Vector3 GetCurvePositionAt(float t)
		{
			return default;
		}
	}
}
