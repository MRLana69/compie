using SYBO.Subway.UI.Schemas;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class RewardContainerColorReceiver : UIElementColorReceiver
	{
		[SerializeField]
		private TextMeshProUGUI _rewardName;

		public override void ApplyColorData(ColorData data)
		{
		}
	}
}
