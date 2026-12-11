using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace UI.DoubleCoinsVideo
{
	public class DoubleCoinsVideoBanner : DoubleCoinsVideo
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _buttonLabel;

		[SerializeField]
		private float _starAnimationPause;

		[SerializeField]
		private float _starCountDown;

		[SerializeField]
		private List<GameObject> _startSpawnPoints;

		[SerializeField]
		private GameObject _starPrefab;

		private List<GameObject> _stars;

		public override void Setup(DoubleCoinsVideoPayload payload)
		{
		}

		public override void SetCoinVisualValue(int coinValue)
		{
		}

		[UsedImplicitly]
		public void ButtonClicked()
		{
		}

		public void AnimateStars()
		{
		}

		private IEnumerator ActivateStars()
		{
			return null;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}
	}
}
