using ABTest;
using UnityEngine;

namespace UI.Popups.ABTestTesterPopupInternal
{
	public class ABTestTesterCellHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _description;

		[SerializeField]
		private SelectPopupButton _selectPayloadButton;

		[SerializeField]
		private UILabel _selectPayloadText;

		[SerializeField]
		private GameObject _offIcon;

		[SerializeField]
		private GameObject _onIcon;

		private bool _currentIconState;

		private ABTestData.ABTestDataItem _testDataItem;

		public void Init(ABTestData.ABTestDataItem testDataItem)
		{
		}

		public void PayloadSelected()
		{
		}

		public void ToggleActive()
		{
		}
	}
}
