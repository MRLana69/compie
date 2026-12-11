using UnityEngine;

namespace SYBO.Subway
{
	public class LegendaryPrefabInstance
	{
		private LegendaryPrefabConfig _config;

		private float _timeToBeVisible;

		private LegendaryPrefabBehaviour _behaviour;

		private bool _isTriggered;

		private bool _isVisible;

		private bool _spawned;

		private GameObject _instance;

		private Transform _characterTransform;

		private float _lastPosZ;

		public LegendaryPrefabInstance(Transform root, LegendaryPrefabConfig config, Transform characterTransform)
		{
		}

		private void HideInstance()
		{
		}

		public void MoveInstanceFrom(float basePos)
		{
		}

		public void Destroy()
		{
		}

		public void UpdateTime(float deltaTime, float playerZ)
		{
		}

		public void WorldRepositioned(float distance)
		{
		}
	}
}
