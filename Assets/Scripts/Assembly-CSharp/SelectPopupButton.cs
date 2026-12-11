using System.Collections.Generic;
using UnityEngine;

public class SelectPopupButton : MonoBehaviour
{
	[SerializeField]
	private List<string> _options;

	private Dictionary<string, string> _actualOptions;

	public bool multiSelect;

	public bool disablePopup;

	[SerializeField]
	private UILabel _currentSelectedLabel;

	private List<string> _selectedItems;

	public List<EventDelegate> onChange;

	public bool returningFromSelect { get; private set; }

	public string value { get; private set; }

	public Dictionary<string, string> multipleValues { get; private set; }

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	public void SetItems(List<string> items, int selectedIndex = 0)
	{
	}

	public void SetItems(Dictionary<string, string> items)
	{
	}

	public void SetSelected(List<string> selected)
	{
	}

	public void SetSelected(Dictionary<string, string> selected)
	{
	}

	private void OnButtonClick()
	{
	}

	private void OnSelectPopupClosed(Dictionary<string, string> selectedItems)
	{
	}

	private void NotifyOnChange()
	{
	}
}
