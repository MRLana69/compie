using System;

namespace SYBO.Subway
{
	[Serializable]
	public class AddressableSeasonalCurrencyVisualSet : AddressableItemVisualSet
	{
		public override string GetCurrentMenuAddress(string modelId = null)
		{
			return null;
		}

		public override string GetCurrentIconAddress(string iconId = null)
		{
			return null;
		}

		private string GetVisualsId()
		{
			return null;
		}
	}
}
