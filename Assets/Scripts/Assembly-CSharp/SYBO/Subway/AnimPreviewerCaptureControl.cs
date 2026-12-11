using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class AnimPreviewerCaptureControl : MonoBehaviour
	{
		[SerializeField]
		private GameObject _popupCaptureDialog;

		[SerializeField]
		private AnimPreviewerCaptureDialog _captureSettingsDialog;

		[SerializeField]
		private ScreenCaptureController _screenController;

		[SerializeField]
		private Button _showMenuButton;

		[SerializeField]
		private Button _settingsButton;

		[SerializeField]
		private Button _takeSnapshotButton;

		[SerializeField]
		private Button _captureAnimationButton;

		private void Awake()
		{
		}

		private void HandleShowMenu()
		{
		}

		private void HandleOpenSettings()
		{
		}

		private void HandleTakeSnapshot()
		{
		}

		private void HandleCaptureAnimation()
		{
		}

		private void OnDisable()
		{
		}
	}
}
