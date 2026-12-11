using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Info;
using SYBO.Subway.Info;
using UI.Screens.CharacterScreenInternal;
using UnityEngine;

public class UICharacterThemeShifter : MonoBehaviour
{
	private const int MAX_NUMBER_OF_CUSTOM_THEMES = 3;

	[SerializeField]
	private GameObject _defaultCharacterThemeButton;

	[SerializeField]
	private GameObject _customCharacterThemeButton;

	[SerializeField]
	private Transform _selectedMarker;

	private Vector3 _distanceBetweenButtons;

	private List<CharacterThemeButton> _customButtons;

	private int _activeTheme;

	private Characters.CharacterId _cachedCharacter;

	private List<Outfit> _currentCharacterThemes;

	private Outfit[] _sortedOutfits;

	[CompilerGenerated]
	private Action<int> m_OnThemeButtonPressed;

	public event Action<int> OnThemeButtonPressed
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

	public void InitValues(Characters.CharacterId charId, int index)
	{
	}

	private void Awake()
	{
	}

	private Outfit[] SortThemes(List<Outfit> themes)
	{
		return null;
	}

	public void MakeCustomThemesAvailable(List<Outfit> themes)
	{
	}

	private void OnDisable()
	{
	}

	private void SetActiveBubbles(CharacterThemeButton btn, Outfit ot, Characters.CharacterId id, int index)
	{
	}

	private void SelectButton(int index)
	{
	}

	private void ThemeButtonPressed(int index)
	{
	}

	public void UpdateUIForCharacter(Characters.CharacterId charId, int outfitIndex)
	{
	}
}
