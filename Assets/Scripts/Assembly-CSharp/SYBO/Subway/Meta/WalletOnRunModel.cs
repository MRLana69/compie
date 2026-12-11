using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class WalletOnRunModel : ModelBase
	{
		public const string FilePath = "wallet_on_run.json";

		[DataMember]
		public int Coins;

		[DataMember]
		public int Keys;

		public override string Identifier => null;

		public override string FileName => null;

		public void Reset()
		{
		}

		public void TransferTo(WalletModel wallet)
		{
		}

		public void Clear()
		{
		}

		public void SetCoins(int totalCoins)
		{
		}

		public void SetKeys(int totalKeys)
		{
		}
	}
}
