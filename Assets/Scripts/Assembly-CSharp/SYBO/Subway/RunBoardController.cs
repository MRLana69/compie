using UnityEngine;

namespace SYBO.Subway
{
	public class RunBoardController : BoardController
	{
		[SerializeField]
		private HoverboardAnimationData _runAnimationData;

		protected override void RefreshPurposeSpecificAdditions()
		{
		}

		public HoverboardAnimationData GetRunAnimationData()
		{
			return null;
		}

		public HoverboardAnimationData GetRunAnimationData(BoardUpgradeConfig[] configs)
		{
			return null;
		}
	}
}
