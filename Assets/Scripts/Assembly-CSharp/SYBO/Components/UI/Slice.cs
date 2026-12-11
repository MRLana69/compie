using System;
using System.Collections.Generic;
using SYBO.Components.Utilities.Attributes;
using SYBO.Subway.State;
using UnityEngine;

namespace SYBO.Components.UI
{
	public class Slice : MonoBehaviour
	{
		public Action OnInitialize;

		public Action OnPrepareShow;

		public Action OnShow;

		public Action OnUpdateContext;

		public Action OnViewFullyShown;

		public Action OnUpdateSlice;

		public Action OnPrepareHide;

		public Action OnHide;

		public Action OnCleanup;

		[SerializeField]
		[Space]
		private string _sliceName;

		[InspectorReadOnly]
		[SerializeField]
		protected List<Camera> _cameraList;

		[InspectorReadOnly]
		[SerializeField]
		private AnimationTargets _animationTargets;

		private int _identifier;

		protected NavigationContext _navigationContext;

		protected LegacyEventLibrary _eventLibrary;

		public int Index;

		private bool _shownOnce;

		public NavigationContext NavigationContext => null;

		public string SliceName => null;

		public int Identifier => 0;

		public int CameraCount => 0;

		public void SetIdentifier(int identifier)
		{
		}

		public void SetNavigationContext(NavigationContext navigationContext)
		{
		}

		public void SetRenderingDepth(int firstCameraDepth)
		{
		}

		public int GetRenderingDepth()
		{
			return 0;
		}

		public AnimationTargets GetAnimationTargets()
		{
			return null;
		}

		public virtual void Initialize()
		{
		}

		public virtual void PrepareShow()
		{
		}

		public virtual void Show()
		{
		}

		public virtual void UpdateContext()
		{
		}

		public virtual void ViewFullyShown()
		{
		}

		public virtual void UpdateSlice()
		{
		}

		public virtual void PrepareHide()
		{
		}

		public virtual void Hide()
		{
		}

		public virtual void Cleanup()
		{
		}

		public Camera GetOrthoCamera()
		{
			return null;
		}

		protected virtual void Awake()
		{
		}

		public void EnableCameras()
		{
		}

		private void ToggleCameras(bool enable)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
