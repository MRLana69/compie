using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public static class SubwayEntityHelper
	{
		private static Collider[] _colliderCache;

		private const float DefaultBoxHeight = 60f;

		public static void FindEntitiesWithinSphere(Vector3 position, float radius, ref List<SubwayEntity> results, int layerMask = -1)
		{
		}

		public static List<SubwayEntity> FindEntitiesWithinBox(Vector3 startPosition, float distance, int layerMask = -1)
		{
			return null;
		}

		public static List<SubwayEntity> FindEntitiesWithinBox(Vector3 startPosition, float distance, float width, float height, int layerMask = -1)
		{
			return null;
		}

		public static IReadOnlyList<SubwayEntity> FindEntitiesInDirection(Vector3 startPosition, Vector3 direction, float distance, int layerMask = -1)
		{
			return null;
		}
	}
}
