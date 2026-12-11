using System.Collections.Generic;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class TabbedSlice : Slice
	{
		[SerializeField]
		protected RadioGroup _radioGroup;

		[SerializeField]
		protected List<TabbedPanel> _tabPanels;

		[SerializeField]
		protected List<ToggleButton> _toggleButtons;

		[SerializeField]
		private bool _forceSingleActiveTabOnAwake;

		[SerializeField]
		private EventChannelTabNavigation _navigationToTabEvent;

		[SerializeField]
		private bool InitializeRadioGroup;

		private int _activeIndex;

		private TabbedPanel _currentTab;

		private bool[] _visitedTabs;

		private TabbedSliceStateInfo _stateInfo;

		protected int ActiveIndex => 0;

		public TabbedPanel CurrentTab => null;

		protected override void Awake()
		{
		}

		public override void PrepareShow()
		{
		}

		protected virtual void HandleTabSelected(int index)
		{
		}

		public override void UpdateContext()
		{
		}

		public override void ViewFullyShown()
		{
		}

		private void ForceSingleActiveTab()
		{
		}
	}
}
