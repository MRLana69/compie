using System.Collections;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class TutorialSlice : Slice
	{
		private const string FreshMovesKey = "ui.tutorial.freshMoves";

		private const string DoubleTapForHoverboardKey = "ui.tutorial.doubleTapForHoverboard";

		private const string YouRockKey = "ui.tutorial.youRock";

		[SerializeField]
		private FadingText _text;

		[SerializeField]
		private float _displayTime;

		[SerializeField]
		private float _fadeTime;

		[SerializeField]
		private Animation _hoverboardAnimation;

		private Coroutine _hideHoverboardCoroutine;

		private bool _forceHoverboardInteraction;

		private TutorialSystem _tutorialSystem;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		private void ShowFreshMovesText()
		{
		}

		private void ShowDoubleTapAnimation()
		{
		}

		private IEnumerator FinishHoverboardShown(float delay)
		{
			return null;
		}

		private void HideDoubleTapAnimation()
		{
		}

		private void ShowDoubleTabText()
		{
		}

		private void ShowYouRockText()
		{
		}
	}
}
