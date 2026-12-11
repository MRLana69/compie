using System;
using UnityEngine;

namespace SYBO.Common
{
	public class CacheBehavior : MonoBehaviour
	{
		[NonSerialized]
		[HideInInspector]
		private Collider _collider;

		[NonSerialized]
		[HideInInspector]
		private bool _hasCollider;

		[NonSerialized]
		[HideInInspector]
		private Renderer _renderer;

		[NonSerialized]
		[HideInInspector]
		private bool _hasRenderer;

		[NonSerialized]
		[HideInInspector]
		private Rigidbody _rigidbody;

		[NonSerialized]
		[HideInInspector]
		private bool _hasRigidbody;

		[NonSerialized]
		[HideInInspector]
		private Rigidbody2D _rigidbody2D;

		[NonSerialized]
		[HideInInspector]
		private bool _hasRigidBody2D;

		[NonSerialized]
		[HideInInspector]
		private Transform _transform;

		[NonSerialized]
		[HideInInspector]
		private bool _hasTransform;

		[NonSerialized]
		[HideInInspector]
		private GameObject _gameObject;

		[NonSerialized]
		[HideInInspector]
		private bool _hasGameObject;

		[NonSerialized]
		[HideInInspector]
		private RectTransform _rectTransform;

		[NonSerialized]
		[HideInInspector]
		private bool _hasRectTransform;

		public Collider collider => null;

		public Renderer renderer => null;

		public Rigidbody rigidbody => null;

		public Rigidbody2D rigidbody2D => null;

		public new Transform transform => null;

		public new GameObject gameObject => null;

		public RectTransform rectTransform => null;
	}
}
