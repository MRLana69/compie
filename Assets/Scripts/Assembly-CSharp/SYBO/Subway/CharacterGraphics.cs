using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterGraphics : MonoBehaviour, ICharacterGraphics, ICharacterAnimationEventListener
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private SkinnedMeshRenderer _mainRenderer;

		[SerializeField]
		private SkinnedMeshRenderer _headRenderer;

		[SerializeField]
		private SkinnedMeshRenderer _outfitRenderer;

		[SerializeField]
		private SkinnedMeshRenderer _sneakersRenderer;

		[SerializeField]
		private SkinnedMeshRenderer _jumpersRenderer;

		[SerializeField]
		private RuntimeAnimatorController _menuAnimatorController;

		[SerializeField]
		private RuntimeAnimatorController _runAnimatorController;

		[SerializeField]
		private ModelAttachPoints _attachPoints;

		[SerializeField]
		private Transform _blendShapeControlTransform;

		[SerializeField]
		private Transform _eyeControlSwitchTransform;

		[SerializeField]
		private BlendShapeListener _headBlendShapeListener;

		[SerializeField]
		private CharacterBlinkController _blinkController;

		[SerializeField]
		private CharacterEyeFocusController _eyeFocusController;

		[SerializeField]
		private CharacterEyesConfig _defaultEyeConfig;

		[CompilerGenerated]
		private Action<CharacterAnimationEventType> m_OnAnimationEventTriggered;

		[CompilerGenerated]
		private Action<RuntimeAnimatorController> m_OnAnimatorControllerChanged;

		private Material _sneakersMaterial;

		private Material _jumpersMaterial;

		private Material _outfitMaterial;

		private OutfitVisualMode _visualMode;

		private int _outfitIndex;

		private ICharacterAnimationProp _currentProps;

		public Animator Animator => null;

		public ModelAttachPoints AttachPoints => null;

		public CharacterBlinkController BlinkController => null;

		public CharacterEyeFocusController EyeFocusController => null;

		public Transform BlendShapeControlTransform => null;

		public Transform EyeControlSwitchTransform => null;

		public int RendererLayer => 0;

		public int OutfitIndex
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public event Action<CharacterAnimationEventType> OnAnimationEventTriggered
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

		public event Action<RuntimeAnimatorController> OnAnimatorControllerChanged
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

		private void Update()
		{
		}

		public void Cleanup()
		{
		}

		public void OnEventTriggered(CharacterAnimationEventType eventType)
		{
		}

		public void ApplyVisuals(CharacterOutfitVisuals visuals)
		{
		}

		public void ConfigureEyes(CharacterEyesConfig eyesConfig)
		{
		}

		public void SetMaterials(Material material)
		{
		}

		public void ResetMaterials()
		{
		}

		public void SetRenderersEnabled(bool enabled)
		{
		}

		public void UseMenuAnimations(RuntimeAnimatorController overrideController = null)
		{
		}

		public void UseRunAnimations(RuntimeAnimatorController overrideController = null)
		{
		}

		public void ApplyAnimatorController(RuntimeAnimatorController controller)
		{
		}

		public void InitializeAnimator()
		{
		}

		public void PauseAnimator()
		{
		}

		public void UnpauseAnimator()
		{
		}

		public IReadOnlyList<GameObject> AddProps(GameObject propsPrefab)
		{
			return null;
		}

		public void RefreshProps()
		{
		}

		public void CleanupProps()
		{
		}

		public void AssignEyeFocusPoint(Transform focusPoint)
		{
		}

		public void EnableEyeAnimations()
		{
		}

		public void DisableEyeAnimations()
		{
		}

		private void UpdateBlinkControlSource()
		{
		}

		private void UpdateEyeFocusSource()
		{
		}

		private void SetMaterial(SkinnedMeshRenderer renderer, Material material)
		{
		}

		public TextureSetObject SetTexture(Texture replacementTexture, CharacterGraphicsRendererFlag flags)
		{
			return null;
		}

		public void RestoreTexture(TextureSetObject set)
		{
		}

		private void SetTextureOn(SkinnedMeshRenderer renderer, Texture replacementTexture, TextureSetObject result, CharacterGraphicsRendererFlag flag)
		{
		}
	}
}
