using System;
using Info;
using SYBO.Subway.Info;
using UnityEngine;

namespace SYBO.Subway.Promotion
{
	[Serializable]
	public class DuoPromotionEntry
	{
		[SerializeField]
		private SYBO.Subway.Info.Characters.CharacterId _characterId;

		[SerializeField]
		private AnimationClip _characterAnimation;

		[SerializeField]
		private bool _useSpecialAssets;

		[SerializeField]
		private int _characterThemeIndex;

		[SerializeField]
		private Vector3 _popupCharacterPosition;

		[SerializeField]
		private Vector3 _popupCharacterRotation;

		[SerializeField]
		private float _popupCharacterScale;

		[SerializeField]
		private Vector3 _storeCharacterPosition;

		[SerializeField]
		private Vector3 _storeCharacterRotation;

		[SerializeField]
		private float _storeCharacterScale;

		[SerializeField]
		private Boards.BoardId _boardId;

		[SerializeField]
		private AnimationClip _boardAnimation;

		[SerializeField]
		private Vector3 _popupBoardPosition;

		[SerializeField]
		private Vector3 _popupBoardRotation;

		[SerializeField]
		private float _popupBoardScale;

		[SerializeField]
		private Vector3 _storeBoardPosition;

		[SerializeField]
		private Vector3 _storeBoardRotation;

		[SerializeField]
		private float _storeBoardScale;

		public SYBO.Subway.Info.Characters.CharacterId CharacterId => SYBO.Subway.Info.Characters.CharacterId.slick;

		public AnimationClip CharacterAnimation => null;

		public bool UseSpecialAssets => false;

		public int CharacterThemeIndex => 0;

		public Boards.BoardId BoardId => Boards.BoardId.normal;

		public Vector3 PopupBoardPosition => default;

		public Vector3 PopupBoardRotation => default;

		public Vector3 PopupBoardScale => default;

		public AnimationClip BoardAnimation => null;

		public Vector3 StoreBoardPosition => default;

		public Vector3 StoreBoardRotation => default;

		public Vector3 StoreBoardScale => default;

		public Vector3 PopupCharacterPosition => default;

		public Vector3 PopupCharacterRotation => default;

		public Vector3 PopupCharacterScale => default;

		public Vector3 StoreCharacterPosition => default;

		public Vector3 StoreCharacterRotation => default;

		public Vector3 StoreCharacterScale => default;
	}
}
