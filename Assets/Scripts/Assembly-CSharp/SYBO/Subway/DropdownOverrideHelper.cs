using UnityEngine;

namespace SYBO.Subway
{
	public class DropdownOverrideHelper : MonoBehaviour
	{
		private enum OverrideType
		{
			AddToExclusiveShowList = 0,
			AddToExclusionList = 1
		}

		[SerializeField]
		private Dropdown.DropdownType _type;

		[SerializeField]
		private ViewConfigId _viewConfigId;

		[SerializeField]
		private OverrideType _overrideType;

		private Dropdown _targetDropdown;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
