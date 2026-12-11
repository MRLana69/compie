using UnityEngine;

namespace UI.Popups.AgeRestrictionPopupInternal
{
	public class ListElementHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _label;

		[SerializeField]
		private Color _defaultColor;

		[SerializeField]
		private Color _selectedColor;

		private ListContentElement _listContentElement;

		private ListContentElementReferences _references;

		private UIPanel _scrollViewPanel;

		private const int threshold = 50;

		public ListContentElement listContentElement => null;

		public void InitCell(ListContentElement lce, ListContentElementReferences references)
		{
		}

		private void Update()
		{
		}

		private void OnClick()
		{
		}
	}
}
