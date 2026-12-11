using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Subway.Services;
using UnityEngine;

namespace SYBO.Subway
{
	public class DataProtectionSlice : Slice
	{
		[SerializeField]
		private SYBOButton _closeButton;

		[SerializeField]
		private SYBOButton _openReportButton;

		[SerializeField]
		private GameObject _dataReadyContainer;

		[SerializeField]
		private GameObject _dataInProgressContainer;

		[SerializeField]
		private GameObject _deleteInProgressContainer;

		[SerializeField]
		private ToggleButton _requestDataCopyToggle;

		[SerializeField]
		private ToggleButton _deleteToggle;

		[SerializeField]
		private SYBOButton _requestButton;

		[SerializeField]
		private GameObject _grayedRequestButton;

		private DataProcessingJob _job;

		private int _jobRequestIndex;

		public override void PrepareShow()
		{
		}

		private void UpdateVisuals()
		{
		}

		public override void PrepareHide()
		{
		}

		private void OnClose()
		{
		}

		private void OnOpenReport()
		{
		}

		private void OnDeleteToggle(bool arg0)
		{
		}

		private void OnDownloadToggle(bool arg0)
		{
		}

		private void UpdateToggles()
		{
		}

		private void OnRequestAction()
		{
		}

		private void OnExecuteDownloadRequest(UIDialogWindowResult uiDialogWindowResult)
		{
		}

		private void OnExecuteDeleteRequest(UIDialogWindowResult uiDialogWindowResult)
		{
		}

		private void RequestStatus()
		{
		}
	}
}
