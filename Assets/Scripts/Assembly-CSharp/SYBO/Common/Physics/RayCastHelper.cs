using UnityEngine;

namespace SYBO.Common.Physics
{
	public class RayCastHelper
	{
		public static readonly RaycastHit[] LastResult;

		private static readonly RaycastHit[] MoreResults;

		public static bool Raycast(Vector3 origin, Vector3 direction, float distance, int layerMask, QueryTriggerInteraction queryTriggerInteraction)
		{
			return false;
		}

		public static bool Raycast(Vector3 origin, Vector3 direction, float distance, int layerMask)
		{
			return false;
		}

		public static bool Raycast(Vector3 origin, Vector3 direction, int layerMask)
		{
			return false;
		}

		public static bool Raycast(Ray ray, float distance, int layerMask)
		{
			return false;
		}

		public static bool RaycastNearest(Vector3 origin, Vector3 direction, float distance, int layerMask)
		{
			return false;
		}
	}
}
