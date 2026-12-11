using System;
using UnityEngine;

namespace SYBO.Common
{
	public class DebugUtils
	{
		public delegate void LineDrawFunc(Vector3 a, Vector3 b);

		public static string FormattedTransformHierarchyString(Transform t)
		{
			return null;
		}

		public static void DrawFunction(Func<float, Vector3> f, float tmin, float tmax, int segments, LineDrawFunc drawFunc)
		{
		}
	}
}
