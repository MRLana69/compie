using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class OwnedBoardEntry
	{
		[DataMember]
		public string ID;

		[DataMember]
		public Dictionary<string, ExpirableValue<bool>> OwnedUpgrades;

		public void AddUpgrade(string upgradeId, bool automaticallyTurnOn = false)
		{
		}

		public bool HasUpgrade(string upgradeId)
		{
			return false;
		}

		public bool IsUpgradeOn(string upgradeId)
		{
			return false;
		}

		public void SetUpgradeState(string upgradeId, bool isOn)
		{
		}

		public void Merge(OwnedBoardEntry otherBoard)
		{
		}

		public List<string> GetActiveUpgrades()
		{
			return null;
		}
	}
}
