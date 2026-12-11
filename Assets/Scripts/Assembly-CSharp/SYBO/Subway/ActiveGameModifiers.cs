using System.Collections.Generic;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway
{
	public class ActiveGameModifiers
	{
		private Dictionary<ModifierSubType, GameModifier> _activeModifiers;

		public void FillWith(Dictionary<string, ExpirableValue<ActiveModifierEntry>> activeUpgrades)
		{
		}

		private void AddModifier(ActiveModifierEntry modifierdata)
		{
		}

		public int GetModifiedValue(ModifierSubType type, int input, bool global = false)
		{
			return 0;
		}

		public float GetModifiedValue(ModifierSubType type, float input, bool global = false)
		{
			return 0f;
		}
	}
}
