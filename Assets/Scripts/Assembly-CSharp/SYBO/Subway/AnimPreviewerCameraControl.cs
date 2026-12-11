using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerCameraControl : MonoBehaviour
	{
		[SerializeField]
		private GameObject _renderCamera;

		[SerializeField]
		private GameObject _popupCameraDialog;

		[SerializeField]
		private AnimPreviewerCameraDialog _cameraDialog;

		[SerializeField]
		private Button _showMenuButton;

		[SerializeField]
		private Button _selectCameraButton;

		[SerializeField]
		private Button _saveCameraButton;

		[SerializeField]
		private Button _loadCameraButton;

		private void Awake()
		{
		}

		private void HandleShowMenu()
		{
		}

		private void HandleSelectCamera()
		{
		}

		private void HandleSaveCamera()
		{
		}

		private void HandleLoadCamera()
		{
		}

		private void OnDisable()
		{
		}
	}
}
