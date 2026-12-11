using UnityEngine;

namespace SYBO.Components.UI
{
	public class NormalizedPositionController : MonoBehaviour
	{
		private RectTransform _canvasRectTransform;

		private float _xPositionNormalized;

		private float _yPositionNormalized;

		private float _xPositionNormalizedLastFrame;

		private float _yPositionNormalizedLastFrame;

		public float XPositionNormalized
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float YPositionNormalized
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
