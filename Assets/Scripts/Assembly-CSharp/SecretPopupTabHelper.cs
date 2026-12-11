using UnityEngine;

public class SecretPopupTabHelper : MonoBehaviour
{
	public enum Tabs
	{
		Tab1 = 0,
		Tab2 = 1,
		Tab3 = 2,
		Tab4 = 3
	}

	[SerializeField]
	private GameObject _tab1ActiveBG;

	[SerializeField]
	private GameObject _tab1InactiveBG;

	[SerializeField]
	private UILabel _tab1Label;

	[SerializeField]
	private GameObject _tab2ActiveBG;

	[SerializeField]
	private GameObject _tab2InactiveBG;

	[SerializeField]
	private UILabel _tab2Label;

	[SerializeField]
	private GameObject _tab3ActiveBG;

	[SerializeField]
	private GameObject _tab3InactiveBG;

	[SerializeField]
	private UILabel _tab3Label;

	[SerializeField]
	private GameObject _tab4ActiveBG;

	[SerializeField]
	private GameObject _tab4InactiveBG;

	[SerializeField]
	private UILabel _tab4Label;

	private void Awake()
	{
	}

	public void Tab1Tapped()
	{
	}

	public void Tab2Tapped()
	{
	}

	public void Tab3Tapped()
	{
	}

	public void Tab4Tapped()
	{
	}

	private void SetTabActivation(Tabs tab)
	{
	}

	private void SetLabelActive(UILabel label, bool isActive)
	{
	}
}
