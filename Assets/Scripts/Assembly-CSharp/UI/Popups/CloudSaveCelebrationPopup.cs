using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.Popups
{
	public class CloudSaveCelebrationPopup : UIPopup
	{
		[SerializeField]
		private UILabel _headline;

		[SerializeField]
		private UILabel _subline;

		[SerializeField]
		private UIWidget _skyline;

		[SerializeField]
		private UIWidget _cloud;

		[SerializeField]
		private UIWidget _checkmark;

		protected override void Init()
		{
		}

		protected override void Show()
		{
		}

		private void Localize()
		{
		}

		private void ApplyColors()
		{
		}

		public override bool ShouldShowTopBar()
		{
			return false;
		}

		public override void BackButtonPressed()
		{
		}

		[UsedImplicitly]
		public void PopupClicked()
		{
		}

		private void Reset()
		{
		}

		private void Animate()
		{
		}

		private IEnumerator AnimateRoutine()
		{
			return null;
		}

		private IEnumerator AnimateAlpha(UIWidget widget, float duration, float from, float to, Func<float, float> easing)
		{
			return null;
		}

		private IEnumerator AnimateScale(UIWidget widget, float duration, Vector3 from, Vector3 to, Func<float, float> easing)
		{
			return null;
		}
	}
}
