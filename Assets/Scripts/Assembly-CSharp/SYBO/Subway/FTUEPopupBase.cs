using SYBO.Subway.Analytics;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class FTUEPopupBase : InfoSlice
	{
		[SerializeField]
		private SendFTUEStepEvent _ftueStepEvent;

		[SerializeField]
		private string _id;

		public override void Show()
		{
		}

		public virtual void ButtonAction()
		{
		}
	}
}
