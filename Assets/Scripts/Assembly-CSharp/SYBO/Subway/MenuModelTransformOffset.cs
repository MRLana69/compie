using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class MenuModelTransformOffset : ICopiable
	{
		[SerializeField]
		private MenuModelPlacement _placement;

		[SerializeField]
		private Vector3 _position;

		[SerializeField]
		private Vector3 _rotation;

		[SerializeField]
		private Vector3 _scale;

		[SerializeField]
		private bool _useScale;

		public MenuModelPlacement Placement => MenuModelPlacement.None;

		public void Apply(Transform transform)
		{
		}

		public static void TryToApplyOffset<T>(T offsetProvider, MenuModelPlacement placement, Transform transform) where T : UnityEngine.Object, IModelOffsetProvider
		{
		}

		public void CopyFrom(object other)
		{
		}
	}
}
