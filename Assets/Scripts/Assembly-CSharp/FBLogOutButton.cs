using JetBrains.Annotations;
using UI.Popups;
using UnityEngine;

public class FBLogOutButton : MonoBehaviour
{
	[SerializeField]
	private UILabel _description;

	[SerializeField]
	private UILabel _title;

	[SerializeField]
	private GameObject _overlay;

	[SerializeField]
	private UISprite _fill;

	[SerializeField]
	private SettingsPopup settingsPopup;

	[UsedImplicitly]
	private void OnClick()
	{
	}

	private void Enable()
	{
	}

	private void OnEnable()
	{
	}
}
