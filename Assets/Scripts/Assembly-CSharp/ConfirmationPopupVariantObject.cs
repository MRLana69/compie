using System;

public struct ConfirmationPopupVariantObject
{
	public string titleText;

	public Func<string> getDescriptionText;

	public string greenButtonText;

	public string redButtonText;

	public Action greenButtonAction;

	public Action redButtonAction;

	public ConfirmationPopupVariantObject(string titleText, Func<string> getDescriptionText, string greenButtonText, string redButtonText, Action greenButtonAction, Action redButtonAction)
	{
		this.titleText = null;
		this.getDescriptionText = null;
		this.greenButtonText = null;
		this.redButtonText = null;
		this.greenButtonAction = null;
		this.redButtonAction = null;
	}
}
