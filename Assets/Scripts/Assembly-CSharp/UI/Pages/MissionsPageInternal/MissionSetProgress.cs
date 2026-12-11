using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace UI.Pages.MissionsPageInternal
{
	public class MissionSetProgress : MonoBehaviour
	{
		[SerializeField]
		private List<UISprite> _fillSprites;

		[SerializeField]
		private AnimationCurve _progressCellScaleEffect;

		[SerializeField]
		private float _bounceEffectDuration;

		[SerializeField]
		private GameObject _mysteryBoxIcon;

		[SerializeField]
		private GameObject _starIcon;

		private const string INACTIVE_DOT = "mission_progress_dot";

		private const string ACTIVE_DOT = "mission_progress_dot_completed";

		private List<GameObject> _cachedBlinks;

		public void SetMissionSetProgress(int progress)
		{
		}

		public void BounceNextProgressDot(Action callback = null)
		{
		}

		public void BounceReward()
		{
		}

		public void ChangeToMysteryBoxReward(bool animate = false)
		{
		}

		public float GetBounceDuration()
		{
			return 0f;
		}

		private IEnumerator BounceObject(UISprite spriteToBounce, float duration, Action callWhenFinished = null)
		{
			return null;
		}

		private void TestBounce1()
		{
		}

		private void TestBounce2()
		{
		}

		private void TestBounce3()
		{
		}

		private void TestBounce(UISprite sprite)
		{
		}

		private void TestMysteryBoxBounce()
		{
		}
	}
}
