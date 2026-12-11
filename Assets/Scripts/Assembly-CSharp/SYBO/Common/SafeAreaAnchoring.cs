using UnityEngine;

namespace SYBO.Common
{
	public class SafeAreaAnchoring : MonoBehaviour
	{
		[SerializeField]
		private SafeAreaAnchoringType _verticalAnchoring;

		[SerializeField]
		private SafeAreaAnchoringType _horizontalAnchoring;

		private RectTransform _rectTransform;

		private Canvas _parentCanvas;

		private Rect _lastSafeAreaRect;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void UpdateAnchoring()
		{
		}

		private Vector2 GetMinAnchor()
		{
			return default;
		}

		private Vector2 GetMaxAnchor()
		{
			return default;
		}

		private Rect GetCameraViewportRect()
		{
			return default;
		}
	}
}
