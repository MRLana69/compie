using DG.Tweening;
using SYBO.Common;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ThinkingOverlay : MonoBehaviour
	{
		[SerializeField]
		private GameObject _mainLayer;

		[SerializeField]
		private Image _background;

		[SerializeField]
		private Image _thinkingSprite;

		[SerializeField]
		private float _displayDelay;

		[SerializeField]
		private EventChannelBool _updateThinkingOverlayEvent;

		private static ThinkingOverlay _instance;

		private int _retainCount;

		private bool _isShowing;

		private float _defaultAlpha;

		private Tween _showSequence;

		public static bool IsShowing => false;

		private void Awake()
		{
		}

		private void SetIsShowing(bool showing)
		{
		}

		private void OnUpdateThinkingOverlay(bool show)
		{
		}

		public static void Show()
		{
		}

		public static void Hide()
		{
		}
	}
}
