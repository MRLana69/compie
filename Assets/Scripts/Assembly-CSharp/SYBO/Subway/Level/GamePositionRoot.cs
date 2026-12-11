using System.Collections.Generic;
using SYBO.Components.Utilities;
using SYBO.Subway.Characters;
using UnityEngine;

namespace SYBO.Subway.Level
{
	public class GamePositionRoot : SingletonMonoBehaviour<GamePositionRoot>
	{
		public const int ZDistanceThreshold = 50000;

		public const int ZDistanceTargetPosition = 1000;

		private int _currentGameOffsetZ;

		private Character _character;

		private HashSet<Transform> _offsetTransforms;

		private HashSet<object> _locks;

		private static GamePositionRoot _instance;

		private static bool _instantiated;

		public float CurrentGameOffsetZ => 0f;

		public new static GamePositionRoot Instance => null;

		private void Start()
		{
		}

		private int GetZDistanceTargetPosition()
		{
			return 0;
		}

		private void LateUpdate()
		{
		}

		public void AddOffsetTransform(Transform transform)
		{
		}

		public void RemoveOffsetTransform(Transform transform)
		{
		}

		public Vector3 GetGamePosition(Transform transform)
		{
			return default;
		}

		public Vector3 GetGamePosition(Vector3 worldPosition)
		{
			return default;
		}

		public Vector3 GetWorldPosition(Vector3 gamePosition)
		{
			return default;
		}

		public float GetWorldPositionZ(float gamePositionZ)
		{
			return 0f;
		}

		public void AddLock(object lockObject)
		{
		}

		public void RemoveLock(object lockObject)
		{
		}

		private void Game_OnGameEnded()
		{
		}

		private void ResetGamePosition()
		{
		}
	}
}
