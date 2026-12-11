using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class TabSelectionReporter : MonoBehaviour
	{
		[SerializeField]
		private string _tabName;

		[SerializeField]
		private ToggleButton _toggleButton;

		[SerializeField]
		private EventChannelTabNavigation _tabNavigationEvent;

		[SerializeField]
		private ViewConfigId _viewConfigId;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void ToggledOn()
		{
		}
	}
}
