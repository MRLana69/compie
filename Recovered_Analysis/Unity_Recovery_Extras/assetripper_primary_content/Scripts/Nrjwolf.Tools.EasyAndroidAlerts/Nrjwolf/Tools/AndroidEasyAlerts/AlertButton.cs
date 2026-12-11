using System;

namespace Nrjwolf.Tools.AndroidEasyAlerts;

public class AlertButton
{
	public ButtonStyle Style;

	public string Title;

	public Action Callback;

	internal string m_Id;

	public AlertButton(string title, Action callback, ButtonStyle style = ButtonStyle.NEUTRAL)
	{
	}
}
