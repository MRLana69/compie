using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerCameraPresetsScrollView : MonoBehaviour
	{
		[Space]
		[SerializeField]
		private ScrollRect _scrollView;

		[SerializeField]
		private GameObject _listEntryPrefab;

		private List<AnimationPreviewerCameraPreset> _cameraPresets;

		[CompilerGenerated]
		private Action<string> m_OnSelectionChanged;

		[CompilerGenerated]
		private Action<string> m_OnSelectionDeleted;

		private List<AnimPreviewerPresetItem> _items;

		public event Action<string> OnSelectionChanged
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

		public event Action<string> OnSelectionDeleted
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

		public void Init(List<AnimationPreviewerCameraPreset> presets)
		{
		}

		private void CleanUp()
		{
		}

		private void HandleOptionSelected(string presetName)
		{
		}

		private void HandleOptionDeleted(string presetName)
		{
		}
	}
}
