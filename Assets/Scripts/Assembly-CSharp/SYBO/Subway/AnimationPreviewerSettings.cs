using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class AnimationPreviewerSettings
	{
		public string Output;

		public string CaptureName;

		public int ResolutionWidth;

		public int ResolutionHeight;

		public bool UseScreenResolution;

		public List<AnimationPreviewerCameraPreset> Presets;

		public void InitializeIfEmpty()
		{
		}

		public bool AddCameraPreset(string name, Camera camera)
		{
			return false;
		}

		public void RemovePreset(string presetName)
		{
		}

		public AnimationPreviewerCameraPreset GetCameraPreset(string presetName)
		{
			return null;
		}
	}
}
