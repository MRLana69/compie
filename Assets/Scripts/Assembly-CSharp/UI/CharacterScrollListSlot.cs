using SYBO.Subway.Info;
using UI.Screens.CharacterScreenInternal;
using UnityEngine;

namespace UI
{
	public class CharacterScrollListSlot : MonoBehaviour
	{
		public int index;

		public Characters.CharacterId characterId;

		public int themeIndex;

		public GameObject model;

		public ScrollListCharacterUI ui;

		public CharacterModelRequest request;

		public bool modelReady => false;

		public void SetEnabledState(bool modelEnabled, bool uiEnabled)
		{
		}

		public void DestroyModel()
		{
		}
	}
}
