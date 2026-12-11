using System.Collections.Generic;
using UI.KScrollView;
using UnityEngine;

namespace UI.Popups.AgeRestrictionPopupInternal
{
	public class ListContentElementAdapter : ListAdapter<ListContentElement>
	{
		private readonly GameObject _ageCellPrefab;

		private readonly ScrollView _scrollView;

		private readonly CenterOnChild _centerOnChild;

		private readonly string _initialContent;

		public ListContentElementAdapter(List<ListContentElement> list, GameObject ageCell, ScrollView scrollView, CenterOnChild centerOnChild, string initialContent)
			: base((List<ListContentElement>)null)
		{
		}

		public override Container GetContainer(Container container, int dataIndex, bool isMeasurePass = false)
		{
			return null;
		}
	}
}
