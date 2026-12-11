using UnityEngine;

namespace SYBO.Subway
{
	public class SmoothVector3
	{
		private Vector3 _velocity;

		public Vector3 Value { get; set; }

		public Vector3 Target { get; set; }

		public Vector3 Duration { get; set; }

		public void Update()
		{
		}

		public static implicit operator Vector3(SmoothVector3 source)
		{
			return default;
		}

		public static implicit operator SmoothVector3(Vector3 source)
		{
			return null;
		}
	}
}
