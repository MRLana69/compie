using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ProductModifier
	{
		[DataMember]
		[Required]
		public string ID;

		[DataMember]
		[Required]
		[EnumAsString]
		public ModifierExpirationStrategy ExpirationStrategy;

		[Required]
		[DataMember]
		public int Duration;

		[Required]
		[DataMember]
		public ModifierData[] Modifiers;

		public float GetTotalMultipliedModifier(ModifierSubType type, bool alsoGlobal)
		{
			return 0f;
		}

		public float GetTotalAddedModifier(ModifierSubType type, bool alsoGlobal)
		{
			return 0f;
		}

		private float GetTotalModifierValue(ModifierSubType type, bool alsoGlobal, ModifierType run, ModifierType global)
		{
			return 0f;
		}
	}
}
