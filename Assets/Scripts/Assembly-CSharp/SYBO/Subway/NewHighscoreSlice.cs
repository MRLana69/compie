using System.Collections;
using DG.Tweening;
using SYBO.Components.UI;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class NewHighscoreSlice : Slice
	{
		[SerializeField]
		private TextMeshProUGUI _highscoreValueText;

		[SerializeField]
		private TextMeshProUGUI _tapToContinueText;

		[SerializeField]
		private float _tapToContinueDelay;

		[SerializeField]
		private Transform _rotatingTransform;

		[SerializeField]
		private Vector3 _targetAngle;

		[SerializeField]
		private MenuCharacter _menuCharacter;

		[SerializeField]
		private float _startZ;

		[SerializeField]
		private AnimationCurve _moveEase;

		[SerializeField]
		private float _moveTime;

		[SerializeField]
		private Transform _characterTranslationRoot;

		[SerializeField]
		private float _animationSpeedStartValue;

		[SerializeField]
		private float _animationSpeedEndValue;

		[SerializeField]
		private AnimationCurve _animationSpeedEase;

		[SerializeField]
		private float _animationSpeedTime;

		private Tween _localMoveTween;

		private bool _allowTapToContinue;

		private NewHighScoreStateInfo _newHighScoreStateInfo;

		private StateInfoWithCallbacks _stateInfoWithCallbacks;

		public override void PrepareShow()
		{
		}

		private void OnCharacterLoaded()
		{
		}

		private void SetupCharacterMovement()
		{
		}

		private void SetAnimationSpeed(float value)
		{
		}

		private float GetAnimationSpeed()
		{
			return 0f;
		}

		private IEnumerator ShowTapToContinueDelayed()
		{
			return null;
		}

		public void HandleTapToContinue()
		{
		}

		public void ShowTapToContinue()
		{
		}

		public override void PrepareHide()
		{
		}
	}
}
