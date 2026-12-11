using System;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterBlinkController : MonoBehaviour
	{
		[SerializeField]
		private int _blinkBlendShapeIndex;

		[SerializeField]
		private float _closedEyeValue;

		[SerializeField]
		private float _openEyeValue;

		private SkinnedMeshRenderer _faceRenderer;

		private BlendShapeListener _headBlendShapeListener;

		private float _blinkTimer;

		private float _blinkWaitTime;

		private bool _isBlinking;

		[NonSerialized]
		private EyeBlinkSettings _blinkSettings;

		public bool IsEyeBeingAnimated { get; set; }

		public void AssignMeshRenderer(SkinnedMeshRenderer faceRenderer)
		{
		}

		public void AssignHeadBlendShapeListener(BlendShapeListener blendShapeListener)
		{
		}

		public void Initialize(EyeBlinkSettings settings)
		{
		}

		public void EnableBlinkIfValid()
		{
		}

		public void DisableBlink()
		{
		}

		private void Update()
		{
		}

		public void Blink()
		{
		}

		private void ToggleBlink()
		{
		}

		private float GetBlinkWaitTime()
		{
			return 0f;
		}
	}
}
