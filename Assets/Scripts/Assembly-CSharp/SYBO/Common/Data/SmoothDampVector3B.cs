using System;
using UnityEngine;

namespace SYBO.Common.Data
{
	[Serializable]
	public class SmoothDampVector3B
	{
		[SerializeField]
		private Vector3 _target;

		[SerializeField]
		private Vector3 _smoothTime;

		private Vector3 _value;

		private Vector3 _velocity;

		public Vector3 Target
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public float TargetX
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TargetY
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TargetZ
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public Vector3 SmoothTime
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 Value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Vector3 Velocity => default;

		public SmoothDampVector3B(Vector3 value, Vector3 smoothTime)
		{
		}

		public void Update()
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
