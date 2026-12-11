using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Storage;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ScreenCaptureController : MonoBehaviour
	{
		[SerializeField]
		private Camera _camera;

		[SerializeField]
		private AnimPreviewerPlayer _animPreviewerPlayer;

		[SerializeField]
		private RawImage _previewRender;

		private RenderTexture _lastRenderTexture;

		private string _captureName;

		private bool _useScreenResolution;

		private int _resolutionWidth;

		private int _resolutionHeight;

		[CompilerGenerated]
		private Action m_OnCaptureReady;

		private int _framesLeftToCapture;

		private int _framesCaptured;

		private bool _capturing;

		private AnimationPreviewerSettings _overrideSettings;

		private AnimationPreviewerCameraPreset _overridePreset;

		private AnimationPreviewerSettings _settings;

		private FileStorage _storage;

		public event Action OnCaptureReady
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void FetchCameraSettings()
		{
		}

		public void TakeScreenShot()
		{
		}

		public void CaptureAnimation()
		{
		}

		private void OnPostRender()
		{
		}

		public void OverwriteSetting(string name, string path, int resolution, AnimationPreviewerCameraPreset preset)
		{
		}

		public void ClearOverrideSettings()
		{
		}

		private void DoSetup()
		{
		}

		private void DoCleanup()
		{
		}

		private void CaptureScreen()
		{
		}

		private void SaveFile(string filePath, byte[] bytes)
		{
		}

		private void OnDestroy()
		{
		}
	}
}
