using UI.Footer;
using UnityEngine;

namespace UI.Pages
{
	public abstract class Page : MonoBehaviour
	{
		[SerializeField]
		protected UIWidget topContainer;

		public abstract void Init(UIWidget pageGuideWidget);

		public abstract void Show();

		public abstract void Hide();

		public virtual void GainFocus()
		{
		}

		public virtual void LoseFocus()
		{
		}

		public abstract FooterButton.FooterPayload GetButtonPayload();

		protected void TopAlign(UIWidget pageGuideWidget)
		{
		}
	}
}
