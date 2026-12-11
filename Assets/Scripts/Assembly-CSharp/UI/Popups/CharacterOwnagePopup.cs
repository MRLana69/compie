using System.Collections.Generic;
using SYBO.Subway.Info;
using UI.KScrollView;
using UnityEngine;

namespace UI.Popups
{
	public class CharacterOwnagePopup : UIPopup
	{
		private class CharacterOwnageListAdapter : ListAdapter<KeyValuePair<Characters.CharacterId, Characters.Model>>
		{
			private GameObject _cellPrefab;

			public CharacterOwnageListAdapter(List<KeyValuePair<Characters.CharacterId, Characters.Model>> items, GameObject cell)
				: base((List<KeyValuePair<Characters.CharacterId, Characters.Model>>)null)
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

		private CharacterOwnageListAdapter _adapter;

		private bool _showAllCharacters;

		[SerializeField]
		private GameObject _offIcon;

		[SerializeField]
		private GameObject _onIcon;

		private List<KeyValuePair<Characters.CharacterId, Characters.Model>> _list;

		protected override float screenOffset => 0f;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		public void ToggleActive()
		{
		}
	}
}
