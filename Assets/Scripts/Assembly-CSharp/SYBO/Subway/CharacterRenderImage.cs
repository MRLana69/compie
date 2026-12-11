using System;
using System.Runtime.CompilerServices;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterRenderImage : MonoBehaviour, IContentRenderImage
	{
		[SerializeField]
		private RenderImage _renderImage;

		[SerializeField]
		private Transform _characterModelRoot;

		[SerializeField]
		private MenuCharacter _characterModel;

		[SerializeField]
		private RuntimeAnimatorController _customAnimator;

		[SerializeField]
		private GameObject _thinkingOverlay;

		[SerializeField]
		private bool _renderOneFrame;

		[SerializeField]
		private MenuModelPlacement _placement;

		[SerializeField]
		private bool _loadAutomatically;

		private Transform _modelRoot;

		private bool _usePoseAnimator;

		[CompilerGenerated]
		private Action<MenuCharacter> m_OnCharacterLoaded;

		public CharacterOutfitIdentifier CurrentCharacter { get; protected set; }

		public event Action<MenuCharacter> OnCharacterLoaded
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public void ShowCharacter(CharacterOutfitIdentifier characterIdentifier, OutfitVisualMode visualMode = OutfitVisualMode.Menu, bool usePoseAnimator = true)
		{
		}

		private void HandleOnCharacterLoaded()
		{
		}

		public void Cleanup()
		{
		}
	}
}
