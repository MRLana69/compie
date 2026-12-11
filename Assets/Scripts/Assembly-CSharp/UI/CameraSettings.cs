using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	public class CameraSettings
	{
		private Dictionary<Type, object> _defaultValues;

		private static CameraSettings _renderTextureCameraSettings;

		public int layer { get; set; }

		public CameraClearFlags clearFlags { get; set; }

		public float nearClipPlane { get; set; }

		public float farClipPlane { get; set; }

		public Color backgroundColor { get; set; }

		public float depth { get; set; }

		public int fieldOfView { get; set; }

		public void ApplySettingsToCamera(Camera camera, CameraSettings overrideCameraSettings)
		{
		}

		private T GetValue<T>(T overrideValue, T defaultCameraValue)
		{
			return default;
		}

		private T GetDefaultValue<T>()
		{
			return default;
		}

		public static void ApplyRenderTextureCameraSettings(Camera camera, CameraSettings overrideCameraSettings = null)
		{
		}
	}
}
