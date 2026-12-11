using DG.Tweening;
using SYBO.Common;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CountdownWidget : MonoBehaviour
	{
		private const float MinCountdownTextSize = 100f;

		private const float MaxCountdownTextSize = 200f;

		private const float CountdownTextScaleSpeed = 0.75f;

		[SerializeField]
		private TMP_Text _labelCountdown;

		[SerializeField]
		private GameObject _mainGroup;

		[SerializeField]
		private BoolVariable _countdownActive;

		[SerializeField]
		private IntVariable _countdownVariable;

		private Tweener _tweener;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnCountdownActiveChanged(bool active)
		{
		}

		private void ScaleCountdownText(int num)
		{
		}
	}
}
