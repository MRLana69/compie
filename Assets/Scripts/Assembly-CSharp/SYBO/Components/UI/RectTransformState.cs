using System;
using UnityEngine;

namespace SYBO.Components.UI
{
	[Serializable]
	internal class RectTransformState : ObjectState<RectTransform>
	{
		[SerializeField]
		private Vector2 _savedAnchorMin;

		[SerializeField]
		private Vector2 _savedAnchorMax;

		[SerializeField]
		private Vector3 _savedAnchored3DPosition;

		[SerializeField]
		private Vector2 _savedSizeDelta;

		[SerializeField]
		private Vector2 _savedPivot;

		[SerializeField]
		private Quaternion _savedLocalRotation;

		[SerializeField]
		private Vector3 _savedLocalScale;

		[SerializeField]
		private int _savedSiblingIndex;

		public override void Save()
		{
		}

		public override void Apply()
		{
		}
	}
}
