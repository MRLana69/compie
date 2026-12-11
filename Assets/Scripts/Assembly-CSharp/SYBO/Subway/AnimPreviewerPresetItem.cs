using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerPresetItem : MonoBehaviour
	{
		[SerializeField]
		private Button _selectButton;

		[SerializeField]
		private Button _deleteButton;

		[SerializeField]
		private TextMeshProUGUI _text;

		private AnimationPreviewerCameraPreset _cameraPreset;

		private Action<string> _onSelectedCallback;

		private Action<string> _onDeletedCallback;

		public void Init(AnimationPreviewerCameraPreset preset, Action<string> onSelectedCallback, Action<string> onDeletedCallback)
		{
		}

		private void RaiseSelected()
		{
		}

		private void RaiseDelete()
		{
		}
	}
}
