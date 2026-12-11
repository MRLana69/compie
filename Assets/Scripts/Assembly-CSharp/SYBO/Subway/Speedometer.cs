using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class Speedometer : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _indicator;

		[SerializeField]
		private List<SpeedometerGear> _gears;

		[SerializeField]
		private float _indicatorRotationTime;

		[SerializeField]
		private Image _baseImage;

		[SerializeField]
		private Color _basePrepared;

		[SerializeField]
		private Color _baseActive;

		private Tweener _indicatorTween;

		private float _indicatorRotation;

		private bool _visible;

		private int _tier;

		public bool Visible
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public int Tier
		{
			set
			{
			}
		}

		private void UpdateVisibility(bool visible)
		{
		}

		private void UpdateTier(int tier, bool discrete = false)
		{
		}
	}
}
