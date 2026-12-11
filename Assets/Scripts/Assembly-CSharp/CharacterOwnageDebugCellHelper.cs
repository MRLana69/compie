using System.Collections.Generic;
using SYBO.Subway.Info;
using UnityEngine;

public class CharacterOwnageDebugCellHelper : MonoBehaviour
{
	[SerializeField]
	private UILabel _title;

	[SerializeField]
	private UILabel _description;

	[SerializeField]
	private GameObject _offIcon;

	[SerializeField]
	private GameObject _onIcon;

	private bool _currentIconState;

	private KeyValuePair<Characters.CharacterId, Characters.Model> _character;

	public void Init(KeyValuePair<Characters.CharacterId, Characters.Model> character)
	{
	}

	public void ToggleActive()
	{
	}
}
