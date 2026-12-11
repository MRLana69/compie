using UI.Screens;

namespace UI.Popups
{
	public abstract class UIPopup : UIScreen
	{
		public virtual void ClosePopup()
		{
		}

		public override void BackButtonPressed()
		{
		}
	}
}
