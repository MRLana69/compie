using System.Collections.Generic;
using ABTest;
using UI.KScrollView;
using UnityEngine;

namespace UI.Popups
{
	public class ABTestTesterPopup : UIPopup
	{
		private class ABTestTesterListAdapter : ListAdapter<ABTestData.ABTestDataItem>
		{
			private GameObject _cellPrefab;

			public ABTestTesterListAdapter(List<ABTestData.ABTestDataItem> identifiers, GameObject cell)
				: base((List<ABTestData.ABTestDataItem>)null)
			{
			}

			public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
			{
				return null;
			}
		}

		[SerializeField]
		private GameObject _cellPrefab;

		[SerializeField]
		private ScrollView _scrollView;

		[SerializeField]
		private GameObject _initializationInfo;

		private ABTestTesterListAdapter _adapter;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}
	}
}
