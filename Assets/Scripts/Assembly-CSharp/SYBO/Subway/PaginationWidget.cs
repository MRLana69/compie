using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class PaginationWidget : MonoBehaviour
	{
		private enum HideMode
		{
			Disable = 0,
			Deselect = 1
		}

		[SerializeField]
		private UIElementSpawner _uiElementSpawner;

		[SerializeField]
		private PageIndicator _indicatorPrefab;

		[SerializeField]
		private HideMode _hideMode;

		private List<PageIndicator> _pages;

		private int _currentPage;

		[CompilerGenerated]
		private Action<int> m_OnPageIndicatorClicked;

		[CompilerGenerated]
		private Action<PageIndicator, int> m_OnPageIndicatorBuilt;

		public int CurrentPage
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public event Action<int> OnPageIndicatorClicked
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

		public event Action<PageIndicator, int> OnPageIndicatorBuilt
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

		public void SetData(int pages, int currentPage)
		{
		}

		public void Refresh()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		public void AnimatePageTransition(float delta, bool cycle = false)
		{
		}

		private void HandleIndicatorClicked(int page)
		{
		}
	}
}
