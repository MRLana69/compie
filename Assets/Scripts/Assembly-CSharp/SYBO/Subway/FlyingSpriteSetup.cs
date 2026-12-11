using System;
using System.Collections.Generic;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	[Serializable]
	public class FlyingSpriteSetup
	{
		[Serializable]
		public class FlyingSpriteAmountMapping
		{
			public int MinAmount;

			public int NumSprites;
		}

		public FlyingSprite Sprite;

		public RewardType RewardType;

		public string RewardId;

		public List<FlyingSpriteAmountMapping> AmountMapping;

		public int SpritesForAmount(int amount)
		{
			return 0;
		}
	}
}
