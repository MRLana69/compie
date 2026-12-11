using System;
using UnityEngine;

namespace UI.KScrollView
{
	public sealed class Container
	{
		public object controlComponent;

		public GameObject prefabInstance;

		public Action onRecycleContainer;

		public Vector2 coordinates;

		public Bounds bounds;

		public int positionIndex;

		public int modelType;

		public float height;

		public float width;

		public bool isMeasured;

		private bool _parentSet;

		public float top;

		public float bottom;

		public float right;

		public float left;

		public Transform modelTransform => null;

		public Container(GameObject prefab)
		{
		}

		public void Measure(bool includeInactive = true)
		{
		}

		public void SetPosition()
		{
		}

		public void SetParent(Transform parent)
		{
		}

		public void SetModelType(int mType)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
