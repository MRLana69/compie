using UnityEngine;

namespace UI.Generic
{
	public class WidgetAlphaAnimation : MonoBehaviour
	{
		[SerializeField]
		private AnimationCurve _curve;

		private float _progress;

		private UIWidget _widget;

		private float _fullCurveLength;

		private void Awake()
		{
		}

		private void Update()
		{
		}
	}
}
