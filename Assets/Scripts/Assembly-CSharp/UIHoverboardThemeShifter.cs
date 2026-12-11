using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Data.Managers;
using Info;
using UI.Screens.BoardScreenInternal;
using UnityEngine;

public class UIHoverboardThemeShifter : MonoBehaviour
{
	private const int MAX_NUMBER_OF_CUSTOM_THEMES = 3;

	[SerializeField]
	private GameObject _defaultHoverboardThemeButton;

	[SerializeField]
	private GameObject _customHoverboardThemeButton;

	[SerializeField]
	private Transform _selectedMarker;

	private Vector3 _distanceBetweenButtons;

	private List<HoverboardThemeButton> _customButtons;

	private Boards.BoardId _cachedBoard;

	private int _cachedThemeIndex;

	private List<HoverboardThemes.HoverboardTheme> _currentBoardThemes;

	private HoverboardThemes.HoverboardTheme[] _sortedThemes;

	private BoardManager.ScreenContext _context;

	[CompilerGenerated]
	private Action<int> m_OnClickedTheme;

	public event Action<int> OnClickedTheme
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

	public void Init(BoardManager.ScreenContext context)
	{
	}

	private HoverboardThemes.HoverboardTheme[] SortThemes(List<HoverboardThemes.HoverboardTheme> themes)
	{
		return null;
	}

	public void MakeCustomThemesAvailable(List<HoverboardThemes.HoverboardTheme> themes)
	{
	}

	private void OnDisable()
	{
	}

	private void SetActiveBubbles(HoverboardThemeButton btn, HoverboardThemes.HoverboardTheme ht, Boards.BoardId boardId, int index, int themeCount)
	{
	}

	private void UpdateSelector(int index)
	{
	}

	public void DisableThemeShifter()
	{
	}

	public void UpdateThemeStates()
	{
	}

	public void ClickedTheme(int index)
	{
	}

	public void ResetThemeSelection()
	{
	}
}
