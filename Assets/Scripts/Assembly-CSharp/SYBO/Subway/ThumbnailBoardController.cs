using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class ThumbnailBoardController : BoardController
	{
		[SerializeField]
		private List<MenuModelTransformOffset> _screenOffsets;

		public override List<MenuModelTransformOffset> Offsets => null;

		protected override void RefreshPurposeSpecificAdditions()
		{
		}
	}
}
