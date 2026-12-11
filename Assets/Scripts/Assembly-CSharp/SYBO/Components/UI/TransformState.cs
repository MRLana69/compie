using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	[Serializable]
	internal class TransformState : ObjectState<Transform>
	{
		[SerializeField]
		private Vector3 _savedPosition;

		[SerializeField]
		private Quaternion _savedRotation;

		[SerializeField]
		private Vector3 _savedScale;

		public override void Save()
		{
		}

		public override void Apply()
		{
		}
	}
}
