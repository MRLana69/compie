using System;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Common
{
	public class UIDialogWindow : Slice
	{
		[SerializeField]
		private TMP_Text _headerText;

		[SerializeField]
		private TMP_Text _contentText;

		[SerializeField]
		private GameObject _cornerCloseButton;

		[SerializeField]
		private TMP_Text _positiveButtonText;

		[SerializeField]
		private GameObject _negativeButton;

		[SerializeField]
		private TMP_Text _negativeButtonText;

		private UIDialogWindowResult _cornerCloseResult;

		private Action<UIDialogWindowResult> _onResultCallback;

		private bool _reportedResult;

		public override void PrepareShow()
		{
		}

		public override void UpdateContext()
		{
		}

		protected virtual void SetDialogContentFromContext()
		{
		}

		protected void SetDialogContentFromStateInfo(UIDialogWindowStateInfo stateInfo)
		{
		}

		public void HandleOnClickCornerCloseButton()
		{
		}

		public void ReportPositiveResult()
		{
		}

		public void ReportNegativeResult()
		{
		}

		private void ReportResultAndClose(UIDialogWindowResult dialogWindowResult)
		{
		}
	}
}
