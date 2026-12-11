using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	[ExecuteInEditMode]
	public class BackgroundCylinderParticles : MonoBehaviour
	{
		[SerializeField]
		private ParticleSystem _particlePrefab;

		[SerializeField]
		private float _cylinderRadius;

		[SerializeField]
		private int _particleClones;

		private List<ParticleSystem> _currentParticleSystems;

		public void ShowParticles()
		{
		}

		public void HideParticles()
		{
		}

		public Vector3[] GetPointsAlongCircle(float radius, int numPoints)
		{
			return null;
		}

		private void OnDrawGizmos()
		{
		}

		public void SetSimulationSpeed(float speed)
		{
		}
	}
}
