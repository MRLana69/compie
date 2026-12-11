using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class UIAnimatedCounting : MonoBehaviour
	{
		[SerializeField]
		private float _countTimePerThousand;

		[SerializeField]
		private float _minCountTime;

		[SerializeField]
		private float _countTimeCap;

		[Space]
		[SerializeField]
		private string _separator;

		[SerializeField]
		private bool _showTarget;

		private TMP_Text _valueText;

		private int _currentValue;

		private int _target;

		private Tween _tween;

		private TMP_Text ValueText => null;

		public void DoUpdate(int target, int maxTarget = -1, bool animate = true, Action callback = null)
		{
		}

		private Tween CreateTween(int target, float forcedDuration = -1f, int currentValue = -1, Action callback = null)
		{
			return null;
		}

		private void UpdateValue()
		{
		}

		public void Reset()
		{
		}
	}
}
