using System;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ActiveModifierEntry
	{
		public string Id;

		public ModifierType Type;

		public ModifierSubType SubType;

		public float Value;
	}
}
