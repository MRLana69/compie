using System.Collections.Generic;
using SYBO.Subway.Info;
using UnityEngine;

namespace UI.Screens.CharacterScreenInternal
{
	public class CharacterModelRequest
	{
		public enum RequestState
		{
			None = 0,
			RequestingBundles = 1,
			BuildingCharacter = 2,
			Finished = 3,
			Cancelled = 4
		}

		public class CharacterBundleRequest
		{
			public readonly Characters.CharacterId characterId;

			public readonly int Theme;

			public readonly string[] AssetBundleNames;

			private int _loadedBundleCount;

			private List<CharacterModelRequest> _requests;

			public CharacterBundleRequest(Characters.CharacterId characterId, int theme)
			{
			}

			public void RegisterModelRequest(CharacterModelRequest modelRequest)
			{
			}

			public bool RemoveModelRequest(CharacterModelRequest modelRequest)
			{
				return false;
			}

			public int GetPriority()
			{
				return 0;
			}

			public void OnBundleLoaded(AssetBundle bundle)
			{
			}
		}

		private const string CHARACTER_MODEL_REQUEST_DEBUG_LOG_TAG = "CharacterModelRequest: ";

		private readonly CharacterListManager _listManager;

		private readonly Characters.CharacterId _characterId;

		private readonly int _theme;

		private readonly int _scrollIndex;

		private readonly bool _synchronous;

		private RequestState _state;

		private int _priority;

		public Characters.CharacterId characterId => Characters.CharacterId.slick;

		public RequestState State => RequestState.None;

		public CharacterModelRequest(Characters.CharacterId charId, int theme, int scrollIndex, CharacterListManager listManager, bool synchronous = false)
		{
		}

		public void SetPriority(int priority)
		{
		}

		public void CancelRequest()
		{
		}

		private void OnCharacterBundlesLoaded()
		{
		}

		private void HandleCompletedRequest(GameObject characterModel)
		{
		}

		private static void Log(string msg, Object context = null)
		{
		}
	}
}
