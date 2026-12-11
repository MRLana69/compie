using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class BaseMainMenuSlice : Slice
	{
		[SerializeField]
		private BoolVariable _muteSpraycanAudio;

		private CharacterInfo _runCharacter;

		public override void PrepareShow()
		{
		}

		public override void PrepareHide()
		{
		}

		public override void ViewFullyShown()
		{
		}

		public virtual void StartRun()
		{
		}

		private void OnCharacterLoaded(bool success)
		{
		}
	}
}
