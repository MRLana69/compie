using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI.RenderTexture
{
	[Serializable]
	public abstract class RenderTextureSetupBase
	{
		[SerializeField]
		protected UITexture texture;

		[SerializeField]
		protected List<RenderTextureObject> renderTextureObjects;

		protected List<GameObject> _objectInstances;

		protected List<GameObject> _objectAnchorsInstances;

		protected RenderTextureManager _renderTextureManager;

		private CameraSettings _cameraSettingsOverride;

		private bool _renderTextureHasBeenInitialized;

		public virtual void Setup(UITexture texture, List<RenderTextureObject> renderTextureObjects, CameraSettings overrideCameraSettings = null, bool copySettings = true)
		{
		}

		public virtual void Setup(CameraSettings overrideCameraSettings = null, bool copySettings = true)
		{
		}

		private void SetupInternal(CameraSettings overrideCameraSettings = null, bool copySettings = true)
		{
		}

		private void OnRenderTextureDisable()
		{
		}

		private void OnRenderTextureEnable()
		{
		}

		protected virtual void OnSetup()
		{
		}

		private void ReleaseRenderTexture()
		{
		}

		protected virtual void OnReleaseRenderTexture()
		{
		}
	}
}
