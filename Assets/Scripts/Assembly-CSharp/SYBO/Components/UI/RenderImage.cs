using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace SYBO.Components.UI
{
	public class RenderImage : MaskableGraphic
	{
		private const int RenderFrameCountTolerance = 20;

		private const int MaxResolution = 512;

		private const CameraEvent RenderingCameraEvent = CameraEvent.BeforeForwardOpaque;

		private const CameraEvent AfterRenderingCameraEvent = CameraEvent.AfterForwardOpaque;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private GameObject _target;

		[SerializeField]
		private bool _setDirtyOnEnable;

		[SerializeField]
		private Vector2Int _forceResolution;

		[SerializeField]
		private bool _renderOneFrame;

		private int _renderOneFrameCount;

		private RenderTexture _renderTexture;

		private CommandBuffer _commandBuffer;

		private List<Renderer> _renderers;

		private bool _hasBuffer;

		public bool RenderOneFrame
		{
			set
			{
			}
		}

		public override Texture mainTexture => null;

		public Camera Camera
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public GameObject Target
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected Vector2Int Resolution => default;

		public void SetDirty()
		{
		}

		private void IssueDrawCall()
		{
		}

		private bool ComputeProjectionMatrix(out Matrix4x4 matrix)
		{
			matrix = default;
			return false;
		}

		protected override void UpdateMaterial()
		{
		}

		private void AddBuffer()
		{
		}

		private void RemoveBuffer()
		{
		}

		protected override void OnEnable()
		{
		}

		private void Update()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		protected virtual void OnInnerDestroy()
		{
		}
	}
}
