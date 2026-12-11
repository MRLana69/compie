using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class TopRunBracketInfoButtonController : MonoBehaviour
	{
		[SerializeField]
		private RectTransform _rectTransform;

		private long _bracketThreshold;

		private int _maxUsers;

		private RewardItemData[] _rewards;

		private string _bracketName;

		private RectTransform _tooltipContainer;

		public void SetData(string bracketName, long bracketThreshold, int maxUsers, RewardItemData[] rewards, RectTransform tooltipContainer)
		{
		}

		public void ButtonClicked()
		{
		}
	}
}
