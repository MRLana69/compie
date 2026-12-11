using System;
using SYBO.Components.UI;

namespace SYBO.Common
{
	public class UIDialogWindowStateInfo : StateInfo
	{
		public UIDialogWindowType DialogWindowType;

		public bool ShowCornerCloseButton;

		public UIDialogWindowResult CornerCloseButtonResult;

		public string HeaderText;

		public string ContentText;

		public string PositiveButtonText;

		public string NegativeButtonText;

		public Action<UIDialogWindowResult> OnResultCallback;

		public static UIDialogWindowStateInfo AsMessage(string title, string message, string label, bool showCornerButton = false, UIDialogWindowResult cornerButtonResult = UIDialogWindowResult.Positive, Action<UIDialogWindowResult> callback = null)
		{
			return null;
		}

		public static UIDialogWindowStateInfo AsChoice(string title, string message, string label, string cancelLabel, bool showCornerButton = false, UIDialogWindowResult cornerButtonResult = UIDialogWindowResult.Positive, Action<UIDialogWindowResult> callback = null)
		{
			return null;
		}
	}
}
