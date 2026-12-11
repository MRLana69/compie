using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.RunnerCore.Entities
{
	[CreateAssetMenu]
	public class MagnetSystem : ScriptableObjectSystem
	{
		[SerializeField]
		private float _relativeSpeedBoost;

		[SerializeField]
		private float _minSpeed;

		private List<MagneticEntity> _entities;

		private Collider[] _colliderCache;

		private void OnEnable()
		{
		}

		public void AddMagneticEntity(MagneticEntity entity)
		{
		}

		public void UpdateMagneticEntities(float characterSpeed)
		{
		}

		public void FindMagneticEntities(Vector3 position, float radius, List<MagneticEntity> results)
		{
		}
	}
}
