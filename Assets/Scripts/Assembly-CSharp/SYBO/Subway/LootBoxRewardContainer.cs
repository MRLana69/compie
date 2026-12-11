using System;
using SYBO.Components.UI;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class LootBoxRewardContainer : ModularRewardContainer3D
	{
		[SerializeField]
		private bool _showText;

		[SerializeField]
		private SYBOButton _infoButton;

		private string _lootBoxName;

		[NonSerialized]
		private LootBoxData _lootBoxData;

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string GetLootBoxNameInternal()
		{
			return null;
		}

		private void HandleInfoButtonClicked()
		{
		}
	}
}
