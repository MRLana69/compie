using System.Collections;
using System.Collections.Generic;
using SYBO.Subway.Info;
using UnityEngine;

namespace UI.Screens.CharacterScreenInternal
{
	public class CharacterListManager
	{
		private const string CHARACTER_LIST_MANAGER_DEBUG_LOG_TAG = "Character List manager: ";

		private readonly CharacterScrollListSlot[] _characterSlots;

		private readonly CharacterScreenManager _screenManager;

		private readonly CharacterScreen _characterScreen;

		public int size => 0;

		public bool allModelsLoaded { get; private set; }

		// C# has no syntax for parameterized property 'Item'.
		public CharacterScrollListSlot get_Item(int index)
		{
			return null;
		}

		public void set_Item(int index, CharacterScrollListSlot value)
		{
		}

		// C# has no syntax for parameterized property 'Item'.
		public CharacterScrollListSlot get_Item(Characters.CharacterId characterId)
		{
			return null;
		}

		public CharacterListManager(int size, CharacterScreen characterScreen)
		{
		}

		public IEnumerator GetEnumerator()
		{
			return null;
		}

		public void DisableAllSlots()
		{
		}

		public void EnableVisibleSlots(int centerIndex)
		{
		}

		public void SetLoadedState(int slotIndex, bool shouldBeLoaded, int priority)
		{
		}

		public void RefreshCharacter(Characters.CharacterId characterId, int themeIndex)
		{
		}

		public void LoadAInitialModels()
		{
		}

		private List<CharacterScrollListSlot> GetPrioritizedPendingSlots(int centerIndex, bool fullList = false)
		{
			return null;
		}

		private void LoadModelsSynchronously(List<CharacterScrollListSlot> pendingSlots)
		{
		}

		public void OnModelLoaded(Characters.CharacterId characterId, int themeIndex, int scrollIndex, GameObject characterModel, bool synchronous)
		{
		}

		private void OnInitialModelLoadingComplete()
		{
		}

		public void UpdateSlotsState(int centerIndex)
		{
		}

		private bool IsWithinRange(int center, int position, int threshold)
		{
			return false;
		}

		private static void Log(string msg, Object context = null)
		{
		}

		private static void LogError(string msg, Object context = null)
		{
		}
	}
}
