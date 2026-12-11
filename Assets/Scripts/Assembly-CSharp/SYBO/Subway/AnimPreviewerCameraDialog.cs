using SYBO.Components.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerCameraDialog : MonoBehaviour
	{
		private const string WarningMessage = "Invalid name!! Choose a different name to save your camera settings : )";

		private const string SuccessMessage = "Camera settings added! You can access to all camera presets upon 'camera/load' selection";

		[SerializeField]
		private Camera _renderCamera;

		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private Button _saveCameraButton;

		[SerializeField]
		private Button _loadCameraButton;

		[SerializeField]
		private GameObject _saveDialog;

		[SerializeField]
		private GameObject _loadDialog;

		[Space]
		[SerializeField]
		private TMP_InputField _inputText;

		[SerializeField]
		private TMP_Text _warningText;

		[SerializeField]
		private TMP_Text _successText;

		[SerializeField]
		[Space]
		private AnimPreviewerCameraPresetsScrollView _scrollView;

		private string _cameraPresetSelected;

		private void Awake()
		{
		}

		private void HandleInputTextChanged(string text)
		{
		}

		public void OpenSaveCameraDialog()
		{
		}

		public void OpenLoadDialog()
		{
		}

		private void OnDeleteSelection(string name)
		{
		}

		private void UpdateLoadButton(string presetName)
		{
		}

		private void HandleSaveCamera()
		{
		}

		private void HandleLoadCamera()
		{
		}

		private void HandleCloseCamera()
		{
		}
	}
}
