using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class PageIndicator : MonoBehaviour
	{
		[SerializeField]
		private Image _image;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private Color _currentPageColor;

		[SerializeField]
		private Color _defaultColor;

		[SerializeField]
		private Color _noPageSelectedColor;

		[CompilerGenerated]
		private Action m_OnClicked;

		public event Action OnClicked
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		private void Awake()
		{
		}

		public void SetNoPageSelected()
		{
		}

		public void SetCurrent(bool current)
		{
		}

		public void AnimateDeselect(float delta)
		{
		}

		public void AnimateSelect(float delta)
		{
		}

		public void OnIndicatorClicked()
		{
		}
	}
}
