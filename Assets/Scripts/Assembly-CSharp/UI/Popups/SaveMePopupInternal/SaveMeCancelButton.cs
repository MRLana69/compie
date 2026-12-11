using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups.SaveMePopupInternal
{
	public class SaveMeCancelButton : MonoBehaviour
	{
		[SerializeField]
		private SaveMePopup _saveMePopup;

		[UsedImplicitly]
		private void OnClick()
		{
		}

		public static void CloseSaveMe()
		{
		}
	}
}
