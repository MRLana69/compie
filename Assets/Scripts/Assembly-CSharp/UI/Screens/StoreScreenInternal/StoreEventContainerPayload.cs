using System;
using UnityEngine;

namespace UI.Screens.StoreScreenInternal
{
	public class StoreEventContainerPayload : ScriptableObject
	{
		public bool enabled;

		public ShopEventContainerCellAppearancePayload cellAppearancePayload;

		public Action<StoreEventContainerSmall> onContainerUpdate;

		public bool useCharacter;

		public bool isBoardBundle;

		public CharacterRenderTextureSetup.EventModelCharacter character;

		public BoardRenderTextureSetup.EventModelBoard board;

		public TimeSpan timeLeft => default;

		public DateTime startTime => default;
	}
}
