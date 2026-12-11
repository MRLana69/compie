using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterEyeFocusController : MonoBehaviour
	{
		private enum FocusState
		{
			LookingAway = 0,
			LookingAtFocusPoint = 1
		}

		[SerializeField]
		private Vector2 _textureOffsetMultiplier;

		[SerializeField]
		private Transform _headTransform;

		[SerializeField]
		private Transform _defaultFocusOrigin;

		[SerializeField]
		private Transform _focusOriginWhenAnimated;

		[SerializeField]
		private Transform _focusTargetWhenAnimated;

		[SerializeField]
		private Vector2 _focusAreaScale;

		[SerializeField]
		private bool _debugMode;

		private Transform _defaultFocusTarget;

		private CharacterBlinkController _blinkController;

		private SkinnedMeshRenderer _faceRenderer;

		private Material[] _faceRendererMaterialsCache;

		[NonSerialized]
		private EyeFocusSettings _focusSettings;

		private FocusState _currentState;

		private float _focusShiftTimer;

		private float _focusShiftWaitTime;

		private Vector3 _originalFocusPosition;

		private Vector2 _currentOffsetLimits;

		private Vector2 _focusAreaSize;

		public bool IsEyeBeingAnimated { get; set; }

		public void Initialize(CharacterGraphics graphics, EyeFocusSettings focusSettings)
		{
		}

		public void AssignMeshRenderer(SkinnedMeshRenderer faceRenderer)
		{
		}

		private void CacheMaterials()
		{
		}

		public void AssignScreenFocusPoint(Transform focusPoint)
		{
		}

		public void EnableEyeFocusIfValid()
		{
		}

		private void Update()
		{
		}

		private void DebugEyeFocus()
		{
		}

		private void UpdateFocusPointPosition()
		{
		}

		private bool IsOffsetWithinLimit(Vector2 offset)
		{
			return false;
		}

		private void UpdateCurrentOffsetLimits()
		{
		}

		private Vector2 GetTextureOffsetFromFocus()
		{
			return default;
		}

		private void UpdateEyeTextureOffset(Vector2 offset)
		{
		}

		private float GetFocusShiftWaitTime()
		{
			return 0f;
		}

		private Vector3 GetPositionInsideFocusArea()
		{
			return default;
		}
	}
}
