using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class UpgradesModel : ModelBase
	{
		public const string FilePath = "upgrades.json";

		[CompilerGenerated]
		private Action<string, int, RewardOrigin> m_OnPowerupLevelChanged;

		[CompilerGenerated]
		private Action m_OnUpgradesChanged;

		public const int MaxPowerupUpgradeLevel = 6;

		[DataMember]
		public Dictionary<string, ExpirableValue<ActiveModifierEntry>> ActiveModifiers;

		[DataMember]
		public Dictionary<string, int> PowerupLevels;

		private List<string> _expiredIds;

		public override string Identifier => null;

		public override string FileName => null;

		public event Action<string, int, RewardOrigin> OnPowerupLevelChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public event Action OnUpgradesChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public int GetPowerupLevel(string powerupId)
		{
			return 0;
		}

		public void CheckExpired(long clientUnixTime)
		{
		}

		public bool HasModifierFor(string modifierId)
		{
			return false;
		}

		public bool HasModifierFor(ModifierType type, ModifierSubType subType)
		{
			return false;
		}

		public string GetModifierIdFor(ModifierType type, ModifierSubType subType)
		{
			return null;
		}

		public bool HasPermanentModifierFor(string modifierId)
		{
			return false;
		}

		public long GetRemainingTimeFor(long clientUnixTime, string modifierId)
		{
			return 0L;
		}

		public long GetRemainingTimeFor(long clientUnixTime, ModifierType type, ModifierSubType subType)
		{
			return 0L;
		}

		public void SetPermanentModifier(ModifierData data)
		{
		}

		public void SetTimedModifier(ModifierData data, long expireTime)
		{
		}

		private void SetModifier(ModifierData data, ExpirationType expireType, long expireTime)
		{
		}

		public void ClearModifier(string type)
		{
		}

		public void UpgradePowerupLevel(string powerupId, int targetLevel, RewardOrigin origin)
		{
		}

		public float GetTotalModifierFor(ModifierType type, ModifierSubType subType)
		{
			return 0f;
		}
	}
}
